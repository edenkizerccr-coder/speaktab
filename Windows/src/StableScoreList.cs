using System;using System.Collections;using System.Collections.Generic;using System.Drawing;using System.Windows.Forms;
using System.Runtime.InteropServices;
namespace AccessibleGuitarTabReader
{
    // Native stable ListView rows: change a label without destroying the focused item.
    public sealed class StableScoreList : ListView
    {
        private readonly ScoreItems rowItems;
        private int updateDepth;
        private bool committing;
        private int pendingSelection=-1,logicalSelection=-1;
        private const int NativeWindowSize=384;
        private int nativeRowStart;
        private bool windowedRows,rebuildingNativeWindow;
        private int pendingArrowKeyUps;
        private readonly ScoreArrowKeyFilter arrowKeyFilter;
        public StableScoreList()
        {
            View=View.Details;HeaderStyle=ColumnHeaderStyle.None;Columns.Add(String.Empty,400);
            MultiSelect=false;HideSelection=false;FullRowSelect=true;LabelWrap=false;Scrollable=true;
            rowItems=new ScoreItems(this);
            arrowKeyFilter=new ScoreArrowKeyFilter(this);
            Application.AddMessageFilter(arrowKeyFilter);
        }
        // Match only key-up partners of horizontal commands already consumed by
        // ReaderForm.ProcessCmdKey. This is local to this app's message loop and
        // exact score HWND, not an operating-system keyboard hook.
        internal void MarkHorizontalCommandKey(Keys key)
        {
            if(key==Keys.Left)pendingArrowKeyUps|=1;
            else if(key==Keys.Right)pendingArrowKeyUps|=2;
        }
        internal void MarkVerticalCommandKey(Keys key)
        {
            if(key==Keys.Up)pendingArrowKeyUps|=4;
            else if(key==Keys.Down)pendingArrowKeyUps|=8;
        }
        private bool FilterArrowKeyUp(ref Message message)
        {
            if((message.Msg!=0x0101 && message.Msg!=0x0105) || !IsHandleCreated || message.HWnd!=Handle)return false;
            int key=message.WParam.ToInt32();int flag=key==(int)Keys.Left?1:key==(int)Keys.Right?2:key==(int)Keys.Up?4:key==(int)Keys.Down?8:0;
            if(flag==0 || (pendingArrowKeyUps&flag)==0)return false;
            pendingArrowKeyUps&=~flag;
            return true;
        }
        protected override void OnLostFocus(EventArgs e){pendingArrowKeyUps=0;base.OnLostFocus(e);}
        protected override void Dispose(bool disposing)
        {
            if(disposing && arrowKeyFilter!=null)Application.RemoveMessageFilter(arrowKeyFilter);
            pendingArrowKeyUps=0;
            base.Dispose(disposing);
        }
        private sealed class ScoreArrowKeyFilter : IMessageFilter
        {
            private readonly StableScoreList owner;
            internal ScoreArrowKeyFilter(StableScoreList owner){this.owner=owner;}
            public bool PreFilterMessage(ref Message message){return owner.FilterArrowKeyUp(ref message);}
        }
        public new ScoreItems Items { get { return rowItems; } }
        // Existing score setup uses the ListBox spelling for these presentation options.
        public bool IntegralHeight { get;set; }
        public bool HorizontalScrollbar { get { return Scrollable; } set { Scrollable=value; } }
        public int SelectedIndex
        {
            get { return IsHandleCreated ? (SelectedIndices.Count==0?-1:nativeRowStart+SelectedIndices[0]) : logicalSelection; }
            set
            {
                if(value<-1||value>=rowItems.Count)throw new ArgumentOutOfRangeException("value");
                if(updateDepth>0){pendingSelection=value;return;}
                if(SelectedIndex==value)return;
                logicalSelection=value;
                if(windowedRows && value>=0 && (value<nativeRowStart || value>=nativeRowStart+base.Items.Count))
                {
                    RebuildNativeWindow(value);
                    return;
                }
                if(IsHandleCreated)
                {
                    // Change focus and selection together: never leave the old row
                    // focused but unselected during a native selection notification.
                    // Only the previously selected/focused rows need clearing. Scanning every score row on each arrow scales with the entire score.
                    int nativeValue=value<0?-1:value-nativeRowStart;
                    var selected=new List<int>();foreach(int index in SelectedIndices)if(index!=nativeValue)selected.Add(index);
                    var focused=base.FocusedItem;if(focused!=null && focused.Index!=nativeValue && !selected.Contains(focused.Index))selected.Add(focused.Index);
                    foreach(int index in selected)SetNativeState(index,0);
                    if(nativeValue>=0){SetNativeState(nativeValue,3);base.Items[nativeValue].EnsureVisible();}
                }
                else
                {
                    int nativeValue=value<0?-1:value-nativeRowStart;
                    for(int i=0;i<base.Items.Count;i++)if(i!=nativeValue){base.Items[i].Focused=false;base.Items[i].Selected=false;}
                    if(nativeValue>=0){base.Items[nativeValue].Selected=true;base.Items[nativeValue].Focused=true;}
                }
            }
        }
        public object SelectedItem { get { int i=SelectedIndex;return i<0?null:rowItems[i]; } }
        [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
        private struct NativeItemState
        {
            public uint mask;public int item,subItem;public uint state,stateMask;
            public IntPtr text;public int textLength,image;public IntPtr parameter;
        }
        [DllImport("user32.dll",CharSet=CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr handle,int message,IntPtr index,ref NativeItemState state);
        private void SetNativeState(int index,uint state)
        {
            var item=new NativeItemState{state=state,stateMask=3};
            SendMessage(Handle,0x102B,new IntPtr(index),ref item);
        }
        public new void BeginUpdate(){if(updateDepth++==0){pendingSelection=SelectedIndex;base.BeginUpdate();}}
        public new void EndUpdate(){if(updateDepth==0)return;if(--updateDepth==0){Commit();base.EndUpdate();}}
        private void RowsChanged(){if(updateDepth==0){pendingSelection=SelectedIndex;Commit();}}
        private void Commit()
        {
            if(committing)return;committing=true;
            try
            {
                int target=updateDepth==0?pendingSelection:SelectedIndex;
                if(target>=rowItems.Count)target=rowItems.Count-1;
                if(rowItems.Count==0)
                {
                    // Clearing a completed score must be one native operation.
                    // Removing its rows one at a time can keep the Reader busy for
                    // many seconds while accessibility clients observe each row.
                    bool hadRows=base.Items.Count>0 || logicalSelection>=0;
                    rebuildingNativeWindow=true;
                    try{base.Items.Clear();}
                    finally{rebuildingNativeWindow=false;}
                    windowedRows=false;
                    nativeRowStart=0;
                    logicalSelection=pendingSelection=-1;
                    if(hadRows)base.OnSelectedIndexChanged(EventArgs.Empty);
                    ResizeColumn();
                    return;
                }
                if(rowItems.Count>NativeWindowSize || windowedRows)
                {
                    windowedRows=rowItems.Count>NativeWindowSize;
                    RebuildNativeWindow(target);
                    return;
                }
                // Appending/removing other rows must not recreate the focused row.
                while(base.Items.Count<rowItems.Count)base.Items.Add(Convert.ToString(rowItems[base.Items.Count]));
                int old=SelectedIndex;
                if(target>=0 && target<base.Items.Count && target!=old)
                {
                    string targetText=Convert.ToString(rowItems[target]);
                    if(base.Items[target].Text!=targetText)base.Items[target].Text=targetText;
                    SelectedIndex=target;
                }
                int common=Math.Min(base.Items.Count,rowItems.Count);
                for(int i=0;i<common;i++)if(i!=target){string text=Convert.ToString(rowItems[i]);if(base.Items[i].Text!=text)base.Items[i].Text=text;}
                if(target>=0 && target<common){string text=Convert.ToString(rowItems[target]);if(base.Items[target].Text!=text)base.Items[target].Text=text;}
                while(base.Items.Count>rowItems.Count)base.Items.RemoveAt(base.Items.Count-1);
                logicalSelection=target;
                ResizeColumn();
            }
            finally{committing=false;}
        }
        // Keep every logical score row, but expose a bounded native window.
        // Accessibility clients otherwise create thousands of native providers
        // during one open. Ordinary arrows retain native identities until they
        // cross the window boundary; all musical labels and indexes stay intact.
        private void RebuildNativeWindow(int selected)
        {
            rebuildingNativeWindow=true;
            base.BeginUpdate();
            try
            {
                int count=Math.Min(NativeWindowSize,rowItems.Count);
                nativeRowStart=windowedRows?Math.Max(0,Math.Min(Math.Max(0,selected)-32,rowItems.Count-count)):0;
                base.Items.Clear();
                var items=new ListViewItem[count];
                for(int i=0;i<count;i++)items[i]=new ListViewItem(Convert.ToString(rowItems[nativeRowStart+i]));
                base.Items.AddRange(items);
                logicalSelection=selected;
                if(selected>=0 && selected<rowItems.Count)
                {
                    int nativeSelected=selected-nativeRowStart;
                    if(IsHandleCreated){SetNativeState(nativeSelected,3);base.Items[nativeSelected].EnsureVisible();}
                    else{base.Items[nativeSelected].Selected=true;base.Items[nativeSelected].Focused=true;}
                }
                ResizeColumn();
            }
            finally{base.EndUpdate();rebuildingNativeWindow=false;}
            base.OnSelectedIndexChanged(EventArgs.Empty);
        }
        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            if(!rebuildingNativeWindow)base.OnSelectedIndexChanged(e);
        }
        protected override void OnHandleCreated(EventArgs e)
        {
            int selected=logicalSelection;base.OnHandleCreated(e);
            int nativeSelected=selected-nativeRowStart;
            if(nativeSelected>=0 && nativeSelected<base.Items.Count){base.Items[nativeSelected].Selected=true;base.Items[nativeSelected].Focused=true;}
        }
        protected override void OnHandleDestroyed(EventArgs e){pendingArrowKeyUps=0;logicalSelection=SelectedIndex;base.OnHandleDestroyed(e);}
        protected override void OnResize(EventArgs e){base.OnResize(e);ResizeColumn();}
        private void ResizeColumn()
        {
            if(Columns.Count==0)return;int width=Math.Max(50,ClientSize.Width-SystemInformation.VerticalScrollBarWidth-4);
            if(rowItems!=null)foreach(object row in rowItems)width=Math.Max(width,Math.Min(32700,TextRenderer.MeasureText(Convert.ToString(row),Font).Width+24));
            if(Columns[0].Width!=width)Columns[0].Width=width;
        }
        public sealed class ScoreItems : IEnumerable
        {
            private readonly StableScoreList owner;private readonly List<object> rows=new List<object>();
            internal ScoreItems(StableScoreList owner){this.owner=owner;}
            public int Count { get { return rows.Count; } }
            public object this[int index]{get{return rows[index];}set{rows[index]=value;owner.RowsChanged();}}
            public int Add(object value){rows.Add(value);owner.RowsChanged();return rows.Count-1;}
            public void Insert(int index,object value){rows.Insert(index,value);owner.RowsChanged();}
            public void Clear(){rows.Clear();owner.RowsChanged();}
            public IEnumerator GetEnumerator(){return rows.GetEnumerator();}
        }
    }
}
