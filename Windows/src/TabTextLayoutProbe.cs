using System;
using System.Collections.Generic;
using AccessibleGuitarTabReader;

internal static class TabTextLayoutProbe
{
    private static void Require(bool pass,string message){if(!pass)throw new Exception(message);}
    private static string[] WithHeading(string heading,string[] rows)
    {
        var result=new List<string>{heading};result.AddRange(rows);return result.ToArray();
    }
    public static int Main()
    {
        try
        {
            string[] numbered={"1|--0--|--2--|","2|-----|-----|","3|-----|-----|","4|-----|-----|","5|-----|-----|","6|-----|-----|"};
            string[] pitched={"e|--0--|--2--|","B|-----|-----|","G|-----|-----|","D|-----|-----|","A|-----|-----|","E|-----|-----|"};
            Require(TabTextLayout.IsMeasureHeading(WithHeading("38-44",numbered),0),"Numeric range above explicit numbered strings was not a heading.");
            Require(TabTextLayout.IsMeasureHeading(WithHeading("111",numbered),0),"Single printed measure number above six explicit strings was not a heading.");
            Require(TabTextLayout.IsMeasureHeading(WithHeading("122 (5/4)",numbered),0),"Measure number with printed meter was mistaken for a seventh string.");
            Require(TabParser.Parse(String.Join("\n",WithHeading("122 (5/4)",numbered))).Events.Count==2,"Printed meter metadata added phantom frets or prevented a complete six-line import.");
            var single=TabParser.Parse(String.Join("\n",WithHeading("111",numbered)));
            Require(single.Events.Count==2&&single.Events[0].Frets[0]==0&&single.Events[1].Frets[0]==2,"A single measure heading became a seventh row or phantom fret.");
            Require(!TabTextLayout.IsMeasureHeading(WithHeading("0",numbered),0),"A bare zero fret became a positive measure heading.");
            Require(TabTextLayout.IsMeasureHeading(WithHeading("82 | 83 |84",numbered),0),"Pipe list above explicit numbered strings was not a heading.");
            Require(TabTextLayout.IsMeasureHeading(WithHeading("38–44",pitched),0),"Range above six pitch labels was not a heading.");
            Require(TabTextLayout.IsMeasureHeading(WithHeading("82|83|84|",pitched),0),"Positive pipe list with terminal pipe was not a heading.");
            Require(!TabTextLayout.IsMeasureHeading(WithHeading("0|",numbered),0),"Bare zero fret/bar became a heading.");
            Require(!TabTextLayout.IsMeasureHeading(WithHeading("10|",numbered),0),"Bare two-digit fret/bar became a heading.");
            Require(!TabTextLayout.IsMeasureHeading(WithHeading("0|10|",numbered),0),"List containing zero became a positive measure heading.");
            Require(!TabTextLayout.IsMeasureHeading(WithHeading("44-38",numbered),0),"Descending range became a heading.");
            string[] bare={"--0--|--2--|","-----|-----|","-----|-----|","-----|-----|","-----|-----|","-----|-----|"};
            Require(!TabTextLayout.IsMeasureHeading(WithHeading("38-44",bare),0),"Unlabelled legacy bodies incorrectly supplied heading context.");
            string[] shuffled=(string[])numbered.Clone();shuffled[4]="6|-----|-----|";
            Require(!TabTextLayout.IsMeasureHeading(WithHeading("38-44",shuffled),0),"Duplicate/missing numeric string labels supplied heading context.");
            string[] spaced=WithHeading("38-44",numbered);spaced[1]="";
            Require(!TabTextLayout.IsMeasureHeading(spaced,0),"Non-immediate staff supplied heading context.");
            Require(!TabTextLayout.IsMeasureHeading(null,0),"Null heading context matched.");
            Require(TabTextLayout.ValidateBars(String.Join("\n",numbered)).Length==0,"Aligned numbered bars rejected.");
            Require(TabTextLayout.ValidateBars(String.Join("\n",WithHeading("38-44",numbered))).Length==0,"Measure heading disrupted bar validation.");
            Require(TabTextLayout.ValidateBars(String.Join("\n",pitched)).Length==0,"Aligned pitched bars rejected.");
            string[] shifted=(string[])numbered.Clone();shifted[2]="3|------|----|";
            Require(TabTextLayout.ValidateBars(String.Join("\n",shifted)).Contains("internal bar"),"Shifted internal bar was not rejected.");
            string[] fewer=(string[])numbered.Clone();fewer[3]="4|----------|";
            Require(TabTextLayout.ValidateBars(String.Join("\n",fewer)).Contains("internal bar"),"Missing internal boundary was not rejected.");
            string[] padding=(string[])numbered.Clone();padding[2]="3|-----|----------|";
            Require(TabTextLayout.ValidateBars(String.Join("\n",padding)).Length==0,"Extra trailing dash padding was rejected.");
            string[] late=(string[])numbered.Clone();late[2]="3|-----|--------9-|";
            Require(TabTextLayout.ValidateBars(String.Join("\n",late)).Contains("closing bar"),"Late fret beyond another row's final boundary was accepted.");
            string[] rest=(string[])numbered.Clone();rest[2]="3|-----|--------R-|";
            Require(TabTextLayout.ValidateBars(String.Join("\n",rest)).Contains("closing bar"),"Late rest beyond another row's final boundary was accepted.");
            string good=String.Join("\n",numbered);string bad=String.Join("\n",shifted);
            Require(TabTextLayout.ValidateBars(good+"\n\n"+bad).Contains("system 2"),"Second-system failure did not identify its location.");
            Require(TabTextLayout.ValidateBars(good)==String.Empty,"Validator mutated a previously valid input.");
            Console.WriteLine("TabTextLayoutProbe passed: contextual numeric headings, preserved bare frets, aligned bars and conservative repair-layout rejection.");
            return 0;
        }
        catch(Exception e){Console.WriteLine("FAIL: "+e.GetBaseException().Message);return 1;}
    }
}
