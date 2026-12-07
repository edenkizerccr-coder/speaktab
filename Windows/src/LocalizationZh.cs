using System.Collections.Generic;

namespace AccessibleGuitarTabReader
{
    // Simplified-Chinese strings for Loc (see Localization.cs for the rules).
    // Keys are the ENGLISH texts with '&' removed, exactly as they appear at
    // runtime after ShortcutAccess.Menus has assigned access keys.
    // Values are usually plain Chinese: ApplyToMenu reuses the item's original
    // English access-key letter, so Alt+letter routes do not change. Values
    // that carry an explicit (&X) are honoured when that letter is free in
    // the same menu (top-level menus and dialog buttons only).
    // Music terms follow the task's glossary: chord symbols stay as written
    // (Em, Bm7, Cmaj7, G, D); string N fret F is "N弦F品"; note values are
    // 全音符/二分音符/四分音符/八分音符/十六分音符; beat 拍, measure/bar 小节,
    // hammer-on 击弦, pull-off 勾弦, slide 滑音, bend 推弦, muted 制音,
    // strum 扫弦, chord 和弦, tempo 速度, loop 循环, playback 播放.
    internal static class Zh
    {
        internal static readonly Dictionary<string, string> Words =
            new Dictionary<string, string>
        {
            // ---- top-level menus (explicit keys, all distinct) ----
            { "File", "文件(&F)" },
            { "Navigate", "导航(&N)" },
            { "Playback", "播放(&P)" },
            { "Practice", "练习(&R)" },
            { "ChatGPT", "ChatGPT(&C)" },
            { "ChatGPT, Claude and Gemini", "ChatGPT、Claude 和 Gemini" },
            { "AI teacher", "AI 教师(&A)" },
            { "Voice control", "语音控制(&V)" },
            { "Settings", "设置(&S)" },
            { "Help", "帮助(&H)" },

            // ---- File menu (final texts after OrganizeFileMenu) ----
            { "Open music file...", "打开音乐文件..." },
            { "Find music...", "查找音乐..." },
            { "Find song tabs and chord charts...", "查找歌曲谱与和弦谱..." },
            { "Find notation (Q)...", "查找记谱 (Q)..." },
            { "Repair with AI...", "用 AI 修复..." },
            { "Repair another file with AI in app...", "在应用内用 AI 修复另一个文件..." },
            { "Repair another file with AI...", "用 AI 修复另一个文件..." }, // 1.0.92
            { "Continue saved PDF repair... (1)", "继续已保存的 PDF 修复... (1)" },
            { "Open repaired MusicXML...", "打开修复后的 MusicXML..." },
            { "Import PDF or scanned music...", "导入 PDF 或扫描乐谱..." },
            { "Import tab from web address...", "从网址导入谱..." },
            { "Ask about or correct reading text...", "询问或修正读谱文本..." },
            { "Open practice demo", "打开练习演示" },
            { "New tab for pasting", "新建粘贴用标签页" },
            { "Paste copied webpage tab", "粘贴复制的网页谱" },
            { "Attach copied chord chart to score", "将复制的和弦谱附加到乐谱" },
            { "Read tab text", "读取六线谱文本" },
            { "Save reading...", "保存读谱..." },
            { "Open saved reading", "打开已保存的读谱" },
            { "Show saved reading in folder", "在文件夹中显示已保存的读谱" },
            { "Copy saved reading path", "复制已保存读谱的路径" },
            { "Review repair notes (K)...", "查看修复说明 (K)..." },
            { "Exit", "退出" },
            { "My readings...", "我的读谱..." },
            { "Export reading copy as text, Markdown or HTML...", "将读谱副本导出为文本、Markdown 或 HTML..." },
            { "Export textual braille BRF...", "导出文本盲文 BRF..." },
            { "Export MIDI... (3)", "导出 MIDI... (3)" },
            { "Correct music in a copy (4)...", "在副本中修正音乐 (4)..." },
            { "Edit as composition (5)...", "作为乐曲来编辑 (5)..." },
            { "Edit as composition...", "编辑为作曲..." }, // 1.0.92
            { "Edit as composition (E)...", "编辑为作曲 (E)..." }, // 1.0.93
            { "Export Guitar Pro as MusicXML (6)...", "将 Guitar Pro 导出为 MusicXML (6)..." },
            { "Export music files... (7)", "导出音乐文件... (7)" },
            { "Other music commands (8)", "其他音乐命令 (8)" },
            { "Find tabs or notation; import web music (8)", "查找六线谱或乐谱；导入网络音乐 (8)" },
            { "PDF and score repair (9)", "PDF 与乐谱修复 (9)" },
            { "Use tabs and chord charts from the clipboard (0)", "使用剪贴板中的谱与和弦谱 (0)" },
            { "Manage reference file...", "管理参考文件..." },
            { "Match copied chords to score", "将复制的和弦与乐谱匹配" },
            { "Manage companion chord or lyric sheet...", "管理配套和弦或歌词谱..." },
            { "New score... (J)", "新建乐谱... (J)" },
            { "Return to composer (2)", "返回作曲器 (2)" },
            { "Prepare repair on ChatGPT website... (Z)", "在 ChatGPT 网站上准备修复... (Z)" },
            { "Choose musical part... (1)", "选择乐器声部... (1)" },

            // ---- Navigate menu ----
            { "Music source or score summary", "音乐源或乐谱摘要" },
            { "Beats and chords: return to score", "节拍与和弦：回到乐谱" },
            { "Explanation of current beat", "当前拍的讲解" },
            { "Tuning", "调弦" },
            { "Reader status: latest message", "读谱状态：最新消息" },
            { "Saved reading path", "已保存的读谱路径" },
            { "Find musical markings", "查找音乐记号" },
            { "Bends", "推弦" },
            { "Slides", "滑音" },
            { "Trills", "颤音" },
            { "Dynamics", "力度" },
            { "Next", "下一个" },
            { "Previous", "上一个" },
            { "Jump to bar or measure", "跳到小节" },
            { "Previous measure", "上一小节" },
            { "Next measure", "下一小节" },
            { "Previous position (Left Arrow in score)", "上一个位置（乐谱中按左方向键）" },
            { "Next position (Right Arrow in score)", "下一个位置（乐谱中按右方向键）" },
            { "First note group (Ctrl+Home in score)", "第一组音符（乐谱中按 Ctrl+Home）" },
            { "Last note group (Ctrl+End in score)", "最后一组音符（乐谱中按 Ctrl+End）" },
            { "Move by beat across all staves", "按拍移动（跨所有谱表）" },
            { "Next beat", "下一拍" },
            { "Previous beat", "上一拍" },
            { "Previous chord change", "上一个和弦变化" },
            { "Next chord change", "下一个和弦变化" },
            { "Measure chords and lyrics...", "小节和弦与歌词..." },
            { "Next played note", "下一个演奏的音符" },
            { "Copy current explanation (Ctrl+C in score)", "复制当前讲解（乐谱中按 Ctrl+C）" },
            { "Braille music panel (5)", "盲文音乐面板 (5)" },
            { "Go to Beat attributes", "转到拍属性" },
            { "Find a marking...", "查找记号..." },
            { "Written picking and strumming", "谱面拨弦与扫弦" },
            { "Written picking and strumming (Z)", "书面拨弦与扫弦 (Z)" },
            { "Score information (key, time, capo and tuning)", "乐谱信息（调、拍号、变调夹与调弦）" },
            { "Score information (K)", "乐谱信息 (K)" },
            { "Pitch-only reading (7)", "仅读音高 (7)" },
            { "Show staff and voice labels (8)", "显示谱表与声部标注 (8)" },
            { "Pitch labels (9)", "音高标注 (9)" },
            { "Skip Beat attributes", "跳过拍属性" },
            { "Piano staff", "钢琴谱表" },
            { "Focus staff 1", "聚焦谱表 1" },
            { "Focus staff 2", "聚焦谱表 2" },
            { "Choose staff...", "选择谱表..." },
            { "Next beat on selected staff", "所选谱表的下一拍" },
            { "Previous beat on selected staff", "所选谱表的上一拍" },
            { "Next written note or rest on selected staff", "所选谱表的下一个书面音符或休止" }, // 1.0.93
            { "Previous written note or rest on selected staff", "所选谱表的上一个书面音符或休止" }, // 1.0.93
            { "Next staff", "下一个谱表" },
            { "Previous staff", "上一个谱表" },
            { "Next note on selected staff", "所选谱表的下一个音符" },
            { "Previous note on selected staff", "所选谱表的上一个音符" },
            { "Read selected staff in this measure", "读本小节所选谱表" },
            { "Current selected staff", "当前所选谱表" },
            { "Read position and musical details", "读位置与音乐细节" },
            { "Read position and musical details (G)", "读取位置与音乐细节 (G)" },
            { "Move through sections", "按段落移动" },
            { "Where am I", "我在哪里" },
            { "Explain this beat", "讲解这一拍" },
            { "Explain next beat", "讲解下一拍" },
            { "Explain previous beat", "讲解上一拍" },
            { "Explain next measure", "讲解下一小节" },
            { "Explain previous measure", "讲解上一小节" },
            { "Explain next chord", "讲解下一个和弦" },
            { "Explain previous chord", "讲解上一个和弦" },
            { "Strings played at this beat", "这一拍弹了哪些弦" },
            { "Strings used in this measure", "这一小节用了哪些弦" },
            { "Printed lyrics at this beat", "这一拍的印刷歌词" },
            { "Current measure summary", "当前小节摘要" },
            { "Current chord or suggestions", "当前和弦或建议" },
            { "Report current tuning", "报告当前调弦" },
            { "Practice tempo", "练习速度" },
            { "Start of last measure", "从最后一小节开始" },
            { "Previous section", "上一段落" },
            { "Next section", "下一段落" },
            { "Go to intro", "转到前奏" },
            { "Go to verse", "转到主歌" },
            { "Go to chorus", "转到副歌" },
            { "Go to bridge", "转到桥段" },
            { "Go to outro", "转到尾奏" },
            { "First string at this beat", "这一拍的第一根弦" },
            { "Previous string at this beat", "这一拍的上一根弦" },
            { "Next string at this beat", "这一拍的下一根弦" },
            { "Last string at this beat", "这一拍的最后一根弦" },
            { "Loop current measure", "循环当前小节" },
            { "Return to open Composer (W)", "返回打开的作曲器 (W)" },

            // ---- Playback menu ----
            { "Play or pause", "播放或暂停" },
            { "Stop", "停止" },
            { "Follow playback", "跟随播放" },
            { "Speed down 10%", "速度减慢 10%" },
            { "Speed up 10%", "速度加快 10%" },
            { "Normal speed (100%)", "正常速度（100%）" },
            { "Current playback speed", "当前播放速度" },
            { "Playback settings", "播放设置" },
            { "Choose instrument sound...", "选择乐器音色..." },
            { "Playback parts...", "播放声部..." },
            { "Play checked parts (M)", "播放勾选的声部 (M)" },
            { "Play notes as you move (2)", "移动时播放音符 (2)" },
            { "Choose SoundFont file... (3)", "选择 SoundFont 文件... (3)" },
            { "Use built-in sounds (4)", "使用内置音色 (4)" },
            { "Acoustic guitar sound (5)", "原声吉他音色 (5)" },
            { "SoundFont acoustic guitar", "SoundFont 原声吉他" },
            { "Original acoustic guitar", "原始录音原声吉他" },
            { "Use automatic SoundFont (6)", "使用自动 SoundFont (6)" },
            { "Silence or resume playback announcements (Q)", "静音或恢复播放播报 (Q)" },

            // ---- Practice menu ----
            { "Skip empty measures during navigation", "导航时跳过空小节" },
            { "Loop a measure range...", "循环一段小节..." },
            { "Set loop start at selected beat", "在所选拍设置循环起点" },
            { "Set loop end and enable repeat", "设置循环终点并开启重复" },
            { "Clear loop", "清除循环" },
            { "Stop automatic playback speed increases", "停止自动提速" },
            { "Automatic speed-increase status", "自动提速状态" },
            { "Four-beat count-in before playback", "播放前四拍预备" },
            { "Capo for playback... (K)", "播放变调夹... (K)" },
            { "Capo for playback", "播放变调夹" },
            { "Capo fret for playback", "播放变调夹品格" },
            { "Playback sounds this many frets above the written fingering. Reading still shows written strings and frets. 0 means no capo.", "播放将按比谱面指法高出这么多品的实际音高发声。读谱仍显示谱面的弦和品格。0 表示不用变调夹。" },
            { "Detected capo: {0}.", "检测到的变调夹：{0} 品。" },
            { "No capo was detected in this reading.", "这份谱里没有检测到变调夹。" },
            { "Capo {0}: playing at sounding pitch.", "变调夹 {0} 品：按实际音高播放。" },
            { "Playback capo set to {0}. Playback sounds at capo pitch; reading still shows written frets.", "播放变调夹已设为 {0} 品。播放按实际音高发声；读谱仍显示谱面品格。" },
            { "Playback capo off. Playback sounds at written pitch.", "播放变调夹已关闭。播放按谱面音高发声。" },
            { "Open music before setting a playback capo.", "请先打开一份谱，再设置播放变调夹。" },
            { "Bookmark this position", "给当前位置加书签" },
            { "Go to most recent bookmark", "转到最近的书签" },
            { "Choose a saved bookmark...", "选择已保存的书签..." },
            { "Write or edit a practice reminder...", "写或编辑练习提醒..." },
            { "Read saved practice note", "读已保存的练习笔记" },
            { "Review saved practice notes...", "查看已保存的练习笔记..." },
            { "Review import summary and uncertainties", "查看导入摘要与不确定处" },
            { "Save current practice position", "保存当前练习位置" },
            { "Concise explanations", "简明讲解" },
            { "Compact string-fret pairs (2-0 = string 2 open)", "紧凑弦品对（2-0 表示 2 弦空弦）" },
            { "Practice drums — no song needed...", "练习鼓——无需歌曲..." },
            { "Stop practice drums (J)", "停止练习鼓 (J)" },
            { "Jump to numbered bookmark (Q)", "跳到编号书签 (Q)" },
            { "Jump to numbered practice note (Z)", "跳到编号练习笔记 (Z)" },
            { "Go to bookmark 1", "转到书签 1" },
            { "Go to bookmark 2", "转到书签 2" },
            { "Go to bookmark 3", "转到书签 3" },
            { "Go to bookmark 4", "转到书签 4" },
            { "Go to bookmark 5", "转到书签 5" },
            { "Go to bookmark 6", "转到书签 6" },
            { "Go to bookmark 7", "转到书签 7" },
            { "Go to bookmark 8", "转到书签 8" },
            { "Go to bookmark 9", "转到书签 9" },
            { "Go to bookmark 10", "转到书签 10" },
            { "Go to practice note 1", "转到练习笔记 1" },
            { "Go to practice note 2", "转到练习笔记 2" },
            { "Go to practice note 3", "转到练习笔记 3" },
            { "Go to practice note 4", "转到练习笔记 4" },
            { "Go to practice note 5", "转到练习笔记 5" },
            { "Go to practice note 6", "转到练习笔记 6" },
            { "Go to practice note 7", "转到练习笔记 7" },
            { "Go to practice note 8", "转到练习笔记 8" },
            { "Go to practice note 9", "转到练习笔记 9" },
            { "Go to practice note 10", "转到练习笔记 10" },
            { "Import practice notes from Markdown... (0)", "从 Markdown 导入练习笔记... (0)" },

            // ---- ChatGPT menu ----
            { "Open or hide written ChatGPT questions", "打开或隐藏 ChatGPT 文字提问" },
            { "Open or hide written AI questions", "打开或隐藏书面 AI 提问" },
            { "Choose answer service (J)", "选择回答服务 (J)" },
            { "Connect ChatGPT", "连接 ChatGPT" },
            { "Refresh models", "刷新模型" },
            { "Focus written question", "聚焦文字提问" },
            { "Read full written answer", "朗读完整书面回答" },
            { "Choose model", "选择模型" },
            { "ChatGPT connection status", "ChatGPT 连接状态" },
            { "Answer service status (N)", "回答服务状态 (N)" },
            { "Temporarily silence ChatGPT speech", "暂时静音 ChatGPT 语音" },
            { "Temporarily silence written answer speech", "暂时静默书面回答语音" },
            { "Resume ChatGPT speech", "恢复 ChatGPT 语音" },
            { "Resume written answer speech", "恢复书面回答语音" },
            { "Replay written answer", "重播书面回答" },
            { "Interpret with ChatGPT (optional, Alt+I)", "用 ChatGPT 解读（可选，Alt+I）" },

            // ---- AI teacher menu ----
            { "Start continuous AI teacher", "启动连续 AI 教师" },
            { "Stop AI teacher and microphone", "停止 AI 教师与麦克风" },
            { "Read AI teacher status (B)", "读取 AI 教师状态 (B)" },
            { "Test AI teacher voice (F)", "测试 AI 教师语音 (F)" },

            // ---- Voice control menu (incl. legacy-only / retired entries) ----
            { "Voice control settings", "语音控制设置" },
            { "Voice control phrases (X)", "语音控制短语 (X)" },
            { "Voice control on/off (G)", "语音控制开/关 (G)" },
            { "Voice control window (J)", "语音控制窗口 (J)" },
            { "Teacher profile and spoken onboarding... (0)", "教师简介与语音引导... (0)" },
            { "Voice settings", "语音设置" },
            { "Choose AI voice", "选择 AI 语音" },
            { "Save voice setup", "保存语音设置" },
            { "AI teacher API access key", "AI 教师 API 访问密钥" },
            { "Faster speech", "语速加快" },
            { "Slower speech", "语速减慢" },
            { "Remember AI teacher access key on/off", "记住 AI 教师访问密钥开/关" },
            { "Explain conversation speech routing", "讲解对话语音路由" },
            { "Voice control, AI teacher and speech help", "语音控制、AI 教师与语音帮助" },
            { "Add alternate lesson reference file...", "添加备用课程参考文件..." },

            // ---- Help menu ----
            { "Guided tutorials...", "引导教程..." },
            { "Braille music course (8)...", "盲文音乐课程 (8)..." },
            { "User guide", "用户指南" },
            { "Help for focused control", "当前控件的帮助" },
            { "Complete keyboard reference", "完整键盘参考" },
            { "Keyboard commands", "键盘命令" }, // 1.0.92
            { "Find a command...", "查找命令..." },
            { "Check for updates", "检查更新" },
            { "Report a bug / email the developer", "报告问题 / 给开发者发邮件" },
            { "Keyboard", "键盘(&K)" },

            // ---- Settings menu groups (explicit keys, all distinct) ----
            { "Reading", "读谱(&R)" },
            { "Playback and practice", "播放与练习(&P)" },
            { "Saved readings", "已保存的读谱(&S)" },

            // ---- Settings > Reading ----
            { "Pitch-only reading...", "仅读音高..." },
            { "Show staff and voice labels...", "显示谱表与声部标注..." },
            { "Pitch labels...", "音高标注..." },
            { "Concise explanations...", "简明讲解..." },
            { "Compact string-fret pairs...", "紧凑弦品对..." },
            { "Skip empty measures during navigation...", "导航时跳过空小节..." },
            { "Nashville numbers...", "纳什维尔数字谱..." },
            { "Skip Beat attributes now...", "现在跳过拍属性..." },
            { "As supplied", "按谱面标注" },
            { "Sounding pitch", "实际音高" },
            { "Guitar staff octave", "吉他谱表八度" },

            // ---- Settings > Playback and practice ----
            { "Speed, tempo and instrument sound...", "速度、拍速与乐器音色..." },
            { "Default speed, tempo and guitar options...", "默认速度、拍速与吉他选项..." },
            { "Apply playback defaults to this reading", "将播放默认值应用到本次读谱" },
            { "Follow playback...", "跟随播放..." },
            { "Play notes as you move...", "移动时播放音符..." },
            { "Four-beat count-in before playback...", "播放前四拍预备..." },
            { "Reader SoundFont", "读谱 SoundFont" },
            { "Use automatic SoundFont...", "使用自动 SoundFont..." },
            { "Choose SoundFont file...", "选择 SoundFont 文件..." },
            { "Use built-in sounds...", "使用内置音色..." },
            { "Built-in acoustic guitar sound", "内置原声吉他音色" },
            { "SoundFont acoustic guitar...", "SoundFont 原声吉他..." },
            { "Original acoustic guitar...", "原始录音原声吉他..." },
            { "MIDI foot pedal control...", "MIDI 脚踏板控制..." },

            // ---- Settings > ChatGPT ----
            { "Speak ChatGPT answers on/off...", "朗读 ChatGPT 回答开/关..." },
            { "Speak written answers on/off...", "朗读书面回答开/关..." },
            { "Restart ChatGPT dictation after replies...", "回复后重启 ChatGPT 听写..." },
            { "Restart written question dictation after replies...", "回答后重启书面提问听写..." },
            { "Choose ChatGPT model...", "选择 ChatGPT 模型..." },
            { "Choose written answer model...", "选择书面回答模型..." },
            { "Connect ChatGPT for questions and repair...", "连接 ChatGPT 提问与修复..." },
            { "Refresh ChatGPT models...", "刷新 ChatGPT 模型..." },
            { "Refresh selected answer models...", "刷新选定的回答模型..." },

            // ---- Settings > AI teacher ----
            { "AI teacher voice and key setup...", "AI 教师语音与密钥设置..." },
            { "Teacher profile and spoken onboarding...", "教师简介与语音引导..." },
            { "Add reference file...", "添加参考文件..." },
            { "Add lesson reference file...", "添加课程参考文件..." },

            // ---- Settings > Voice control ----
            { "Local voice command settings...", "本地语音命令设置..." },

            // ---- Settings direct items ----
            { "Set up Braille for JAWS...", "为 JAWS 设置盲文..." },
            { "Show welcome guide at startup...", "启动时显示欢迎指南..." },
            { "Customize keyboard shortcuts...", "自定义键盘快捷键..." },
            { "Choose saved readings folder...", "选择已保存读谱的文件夹..." },

            // ---- Reader form (labels, status, part selector) ----
            { "Ctrl+O: Open music.\r\nAlt+F, then F: Find music.", "Ctrl+O：打开音乐。\r\nAlt+F，然后按 F：查找音乐。" },
            { "Music source or score summary (Ctrl+1):", "音乐源或乐谱摘要（Ctrl+1）：" },
            { "Current beat (Ctrl+2; Left and Right Arrow continue across measures):", "当前拍（Ctrl+2；左右方向键可跨小节继续）：" },
            { "Playback tuning (open Tuning with Ctrl+4):", "播放调弦（按 Ctrl+4 打开调弦）：" },
            { "Custom, high to low:", "自定义，由高到低：" },
            { "Saved text file path (Ctrl+5):", "已保存文本文件路径（Ctrl+5）：" },
            { "Musical part:", "乐谱声部：" },
            { "Play parts together", "一起播放各声部" },
            { "Choose playback parts", "选择播放声部" },
            { "Ctrl+O opens a file. Ctrl+V pastes a tab link or music.", "Ctrl+O 打开文件。Ctrl+V 粘贴谱链接或音乐。" },
            { "No text file saved for this reading yet. Press Ctrl+S to save one.", "本次读谱尚未保存文本文件。按 Ctrl+S 保存。" },
            { "Standard", "标准调弦" },
            { "Drop D", "降 D 调弦" },
            { "Half step down", "降半音" },
            { "Custom", "自定义" },

            // ---- Settings dialogs (ReaderSettingDialog / PlaybackSettingsForm /
            // TeacherVoiceSetupDialog). Button letters avoid the F,N,P,H,C,V,R
            // seed set of ShortcutAccess.Buttons, so they survive OnShown.
            { "Apply", "应用(&Y)" },
            { "Cancel", "取消(&X)" },
            { "Continue", "继续(&J)" },
            { "Save", "保存(&S)" },
            { "Save defaults", "保存默认设置(&S)" },
            { "Open welcome guide now", "现在打开欢迎指南(&D)" },
            { "Default playback settings", "默认播放设置" },
            { "Instrument sound for this reading:", "本次读谱的乐器音色：" },
            { "Playback speed, percent (100 = normal):", "播放速度，百分比（100 为正常）：" },
            { "Practice tempo when no score tempo is supplied, BPM:", "无乐谱速度时用的练习速度，BPM：" },
            { "Steady down-strums for chord-only charts (practice suggestion)", "仅和弦谱的平稳下扫弦（练习建议）" },
            { "Enhanced acoustic guitar sound", "增强原声吉他音色" },
            { "These settings apply to new readings. A reading with saved playback settings uses its own values. To use these defaults in an open reading, return to Settings and choose Apply playback defaults to this reading.", "这些设置适用于新的读谱。已保存播放设置的读谱用自己的值。要在打开的读谱中使用这些默认值，回到“设置”，选择“将播放默认值应用到本次读谱”。" },
            { "Automatic uses the score instrument. Apply confirms your settings; Ctrl+S saves them with the reading.", "“自动”使用乐谱中的乐器。“应用”确认设置；Ctrl+S 随读谱保存。" },
            { "AI teacher voice and key setup", "AI 教师语音与密钥设置" },
            { "AI teacher API access key:", "AI 教师 API 访问密钥：" },
            { "Remember this AI teacher key securely on this Windows account", "在此 Windows 帐户上安全记住该 AI 教师密钥" },
            { "AI voice:", "AI 语音：" },
            { "Teacher microphone:", "教师麦克风：" },
            { "Speech speed:", "语速：" },
            { "The ChatGPT account sign-in for written questions is separate. Saving here does not start the teacher microphone.", "文字提问用的 ChatGPT 帐户登录是分开的。在此保存不会启动教师麦克风。" },
            { "Review the choices, then Save or Cancel.", "检查选项，然后按“保存”或“取消”。" },

            // ---- ReaderSettingDialog titles: same captions WITHOUT "..." ----
            // (AddSetting/AddSettingsAction trim the dots for the dialog title,
            // so the menu "..." entries above do not match these.)
            { "Pitch-only reading", "仅读音高" },
            { "Show staff and voice labels", "显示谱表与声部标注" },
            { "Pitch labels", "音高标注" },
            { "Compact string-fret pairs", "紧凑弦品对" },
            { "Nashville numbers", "纳什维尔数字谱" },
            { "Skip Beat attributes now", "现在跳过拍属性" },
            { "Speed, tempo and instrument sound", "速度、拍速与乐器音色" },
            { "Default speed, tempo and guitar options", "默认速度、拍速与吉他选项" },
            { "Play notes as you move", "移动时播放音符" },
            { "Use automatic SoundFont", "使用自动 SoundFont" },
            { "Choose SoundFont file", "选择 SoundFont 文件" },
            { "Use built-in sounds", "使用内置音色" },
            { "Playback parts", "播放声部" },
            { "Local voice command settings", "本地语音命令设置" },
            { "Teacher profile and spoken onboarding", "教师简介与语音引导" },
            { "Add lesson reference file", "添加课程参考文件" },
            { "Speak ChatGPT answers on/off", "朗读 ChatGPT 回答开/关" },
            { "Restart ChatGPT dictation after replies", "回复后重启 ChatGPT 听写" },
            { "Choose ChatGPT model", "选择 ChatGPT 模型" },
            { "Connect ChatGPT for questions and repair", "连接 ChatGPT 提问与修复" },
            { "Refresh ChatGPT models", "刷新 ChatGPT 模型" },
            { "Set up Braille for JAWS", "为 JAWS 设置盲文" },
            { "Show welcome guide at startup", "启动时显示欢迎指南" },

            // ---- Settings help text (ReaderForm.SettingsHelp) ----
            { "Press Alt+S in the Reader to open Settings. Press R for Reading, P for Playback and practice, C for ChatGPT, Claude and Gemini, A for AI teacher, V for Voice control, K for Keyboard, S for Saved readings, W for the welcome guide, or L for Interface language. With any first-level Settings group highlighted, Enter opens that group; Reading then selects Pitch-only reading. Right Arrow opens Help, the next top-level menu. For note names in any interface language, press Alt+S, then R, then M and choose Do, Re, Mi or C, D, E. Inside an opened Settings group, Left and Right Arrow keep their usual submenu behavior. Help > Find a command is Alt+H, then F, or Ctrl+Alt+P. After you open a setting dialog, its named control has focus. Press Tab to read what it does and Shift+Tab to return. Tab to Apply or Save to confirm a change, or press Escape to cancel the dialog.", "在读谱器中按 Alt+S 打开设置。按 R 选“阅读”，P 选“播放与练习”，C 选“ChatGPT、Claude 和 Gemini”，A 选“AI 教师”，V 选“语音控制”，K 选“键盘”，S 选“已保存的读谱”，W 选欢迎指南，L 选界面语言。选中任意一级设置分组后按 Enter 打开该分组；在“阅读”里接着选“仅读音高”。按右方向键打开“帮助”，即下一个顶级菜单。在任何界面语言下设置音名：按 Alt+S，再按 R，再按 M，选择 Do、Re、Mi 或 C、D、E。在已打开的设置分组里，左右方向键保持常规子菜单行为。“帮助 > 查找命令”是 Alt+H 然后按 F，或 Ctrl+Alt+P。打开设置对话框后，焦点落在具名控件上。按 Tab 了解其作用，按 Shift+Tab 返回。按 Tab 到“应用”或“保存”确认更改，或按 Esc 取消对话框。" },
            { "Up and Down Arrow read simultaneous notes. Left and Right Arrow move through the entire score across measure boundaries. Control Left and Control Right jump by measure. Alt Left and Alt Right go to written or labelled possible chord changes.", "上下方向键读同时发声的音符。左右方向键可跨小节移动，遍历整首乐谱。Ctrl+左/右方向键按小节跳转。Alt+左/右方向键跳到谱面写明或标出的可能和弦变化处。" },
            { "Full details of the selected beat. F1 explains the reading styles. Read with text navigation keys in NVDA, JAWS, or another screen reader.", "所选拍的完整详情。按 F1 了解读谱方式。用 NVDA、JAWS 或其他读屏软件的文本导航键阅读。" },
            { "Paste or type six-string plain text tablature, then press Control Enter to parse", "粘贴或输入六弦纯文本谱，然后按 Ctrl+Enter 解析" },
            { "Open a score, saved reading, score project, PDF or scanned image.", "打开乐谱、已保存的读谱、乐谱工程、PDF 或扫描图片。" },
            { "SpeakTab - an accessible tab and score reader", "SpeakTab——无障碍谱与乐谱阅读器" },
            { "Practice playback setting, separate from source-supplied tuning. Choose Standard, Drop D, half step down, or Custom.", "练习播放设置，与谱面提供的调弦分开。可选标准调弦、降 D 调弦、降半音或自定义。" },
            { "Enter six notes such as E4 B3 G3 D3 A2 E2, then press Control Enter", "输入六个音，如 E4 B3 G3 D3 A2 E2，然后按 Ctrl+Enter" },
            { "Current app status", "当前应用状态" },
            { "Ctrl+S saves this reading in its song folder. Closing or switching asks before saving unsaved work. Press Control 2 to read the tab. Use Control A and Control C to copy this path.", "Ctrl+S 把本次读谱保存在歌曲文件夹中。关闭或切换前会先询问是否保存未保存的工作。按 Ctrl+2 读谱。用 Ctrl+A 与 Ctrl+C 复制此路径。" },
            { "Read with a screen reader's text navigation or read-all command, or with Braille", "用读屏软件的文本导航或全文朗读命令阅读，或用盲文阅读" },
            { "Read this source text or score summary with a screen reader such as JAWS or NVDA, or a Braille display. Press Control N to paste another tab.", "用 JAWS、NVDA 等读屏软件或盲文显示器读这段源文本或乐谱摘要。按 Ctrl+N 粘贴另一份谱。" },
            { "Paste chord bars or six-string text tab here, then press Control Enter to read it.", "在此粘贴和弦小节或六弦文本谱，然后按 Ctrl+Enter 阅读。" },
            { "The reading will appear here after you paste a compatible chart or tab and press Control Enter.", "粘贴兼容的谱表并按 Ctrl+Enter 后，读谱会出现在这里。" },
            { "Text extracted from the file, including PDFs. Press Control Enter to read it again.", "从文件提取的文本，包括 PDF。按 Ctrl+Enter 重新阅读。" },
            { "Left and Right Arrow move through the tab. Up and Down Arrow inspect strings sounding together. Plain tab beat labels are estimates.", "左右方向键在谱中移动。上下方向键检查同时发声的弦。纯文本谱的拍标注只是估计。" },
            { "Read the complete file with a screen reader or Braille display. Ctrl+1 returns to this text. No music positions were found.", "用读屏软件或盲文显示器读完整文件。按 Ctrl+1 回到这段文本。未找到音乐位置。" },
            { "This text file has no chord, fret, or measure positions.", "此文本文件没有和弦、品位或小节位置。" },
            { "Repair the currently open score with AI in SpeakTab. The original music is preserved.", "在 SpeakTab 中用 AI 修复当前打开的乐谱。原始音乐保留不变。" },
            { "Prepare a correction request for the ChatGPT website. Copy or save the prepared prompt and return the corrected music to SpeakTab.", "为 ChatGPT 网站准备一份修正请求。复制或保存准备好的提示词，再把修正后的音乐交回 SpeakTab。" },
            { "Open an editable correction copy of the imported music. The source file remains unchanged.", "打开导入音乐的一份可编辑修正副本。源文件保持不变。" },
            { "Match copied chord changes to a timed six-string Guitar Pro score. This does not attach a reference file.", "将复制的和弦变化匹配到一份带时序的六弦 Guitar Pro 乐谱。这不会附加参考文件。" },
            { "Add or remove one separate tab, score, chord or lyric reference file for written ChatGPT and the AI teacher.", "为文字 ChatGPT 与 AI 教师添加或移除一份单独的谱、乐谱、和弦或歌词参考文件。" },
            { "Search tabs, chord charts and notation scores together by artist or title.", "按艺术家或标题一起搜索谱、和弦谱与记谱乐谱。" },
            { "Open the same reference file picker as File > Manage reference file > Add reference file. Ctrl+Alt+F opens it directly.", "打开与“文件 > 管理参考文件 > 添加参考文件”相同的参考文件选择器。Ctrl+Alt+F 直接打开。" },
            { "Explain the control that has focus. F1 opens the same help.", "讲解当前聚焦的控件。按 F1 打开同样的帮助。" },
            { "Open the complete searchable text list of keyboard commands and menu routes.", "打开键盘命令与菜单路径的完整可搜索文本列表。" },
            { "Change optional key assignments and save them for later sessions. Basic Windows commands keep their assigned keys.", "更改可选按键分配并保存，供以后使用。基本 Windows 命令保持原有按键。" },
            { "Search for a command by name or shortcut and run a menu action.", "按名称或快捷键搜索命令并运行菜单操作。" },
            { "Open the Braille music course directly. Its 23 checked exercises include a button for the 22 reading lessons. Guided tutorials also offers separate buttons for both.", "直接打开盲文音乐课程。它的 23 个检查式练习里有通往 22 个阅读课的按钮。引导教程中也有各自独立的按钮。" },
            { "Read the in-app guide by heading, or use its Open full Word manual button.", "按标题阅读应用内指南，或用它的“打开完整 Word 手册”按钮。" },
            { "Pause ChatGPT answer audio temporarily. The saved Speak ChatGPT answers choice remains available.", "暂时暂停 ChatGPT 回答音频。已保存的“朗读 ChatGPT 回答”选项保持可用。" },
            { "Resume ChatGPT answer audio when spoken answers are enabled.", "在朗读回答已开启时恢复 ChatGPT 回答音频。" },
            { "Enter opens a highlighted Settings group; Reading then selects Pitch-only reading. Right Arrow on the first-level Settings list opens Help, the next top-level menu. Help > Find a command is Alt+H, then F, or Ctrl+Alt+P.", "按 Enter 打开高亮的设置分组；在“阅读”里接着选“仅读音高”。在第一级设置列表上按右方向键打开“帮助”，即下一个顶级菜单。“帮助 > 查找命令”是 Alt+H 然后按 F，或 Ctrl+Alt+P。" },
            { "Choose the display language. English or Chinese (Simplified).", "选择显示语言：英文或中文（简体）。" },
            { "Open file", "打开文件" },
            { "Add reference file", "添加参考文件" },
            { "Instrument sound", "乐器音色" },
            { "Playback speed", "播放速度" },
            { "Steady down-strums", "平稳下扫弦" },
            { "Automatic uses the instrument named in the score. Choosing another sound changes only how existing notes are played; it cannot add missing notes or parts. Apply confirms it. Ctrl+S saves it with the reading.", "“自动”使用乐谱中注明的乐器。选择其他音色只改变已有音符的演奏方式，无法增加缺失的音符或声部。“应用”确认选择。Ctrl+S 随读谱保存。" },
            { "100 percent plays at the score's tempo. 50 percent takes twice as long. This scales the written or practice tempo throughout playback.", "100% 按乐谱的速度播放。50% 用两倍时间。这会在整个播放中缩放谱面或练习速度。" },
            { "Enter quarter-note beats per minute for music that gives no tempo. Written tempo marks take priority. Playback speed then scales the result.", "为没有给出速度的音乐输入四分音符每分钟拍数。谱面速度标记优先。播放速度再缩放结果。" },
            { "Add even down-strums for practice when a chord chart has no written strumming rhythm. Written note rhythms retain their timing.", "在和弦谱没有书面扫弦节奏时，为练习加上均匀的下扫弦。书面音符节奏保持原有时值。" },
            { "Add stereo room sound to the supported acoustic guitar playback. Leave unchecked for the standard guitar sound.", "为支持的原声吉他播放加上立体声房间音效。不勾选则用标准吉他音色。" },
            { "Selected playback sound", "所选播放音色" },
            { "Sound: acoustic guitar. Reader SoundFont in Settings chooses the bank; the two guitar sounds work only in built-in mode. Written rhythm and rests are used when available. Supported barline repeats and numbered endings play as written. Other jumps and expressive techniques may be approximate.", "音色：原声吉他。“设置”中的读谱 SoundFont 选择音色库；两种吉他音色仅在内置模式下有效。有书面节奏与休止时按谱演奏。支持的小节线反复与数字结尾按谱演奏。其他跳跃与表情技巧可能只是近似。" },
            { "Sound: piano or keyboard playback. Written rhythm and rests are used when available. Supported barline repeats and numbered endings play as written. Other jumps and expressive techniques may be approximate.", "音色：钢琴或键盘播放。有书面节奏与休止时按谱演奏。支持的小节线反复与数字结尾按谱演奏。其他跳跃与表情技巧可能只是近似。" },
            { "Sound: guitar playback. Reader SoundFont in Settings chooses the sound bank. Written rhythm and rests are used when available. Supported barline repeats and numbered endings play as written. Other jumps and expressive techniques may be approximate.", "音色：吉他播放。“设置”中的读谱 SoundFont 选择音色库。有书面节奏与休止时按谱演奏。支持的小节线反复与数字结尾按谱演奏。其他跳跃与表情技巧可能只是近似。" },
            { "Choose an instrument sound for this reading. Written rhythm and rests are used when available. Supported barline repeats and numbered endings play as written. Other jumps and expressive techniques may be approximate.", "为本次读谱选择一种乐器音色。有书面节奏与休止时按谱演奏。支持的小节线反复与数字结尾按谱演奏。其他跳跃与表情技巧可能只是近似。" },
            { "SpeakTab updates", "SpeakTab 更新" },
            { "Update status", "更新状态" },
            { "Download and install", "下载并安装(&I)" },
            { "Check again", "重新检查(&J)" },
            { "Close", "关闭(&B)" },
            { "Open official downloads", "打开官方下载页(&D)" },
            { "Open official SpeakTab downloads for a manual update", "打开官方 SpeakTab 下载页以手动更新" },
            { "SpeakTab update", "SpeakTab 更新" },
            { "Install SpeakTab update", "安装 SpeakTab 更新" },
            { "Save any music edits first. Download the verified update and restart SpeakTab to install it?", "请先保存音乐编辑。下载已验证的更新并重启 SpeakTab 进行安装吗？" },
            { " is available. Open the updater?", " 有新版本。打开更新程序吗？" },
            { "The update could not be installed. Previous files were restored where possible. Recovery copy: ", "更新未能安装。以前的文件已尽可能恢复。恢复副本：" },
            { "not created", "未创建" },
            { "Checking official SpeakTab releases...", "正在检查 SpeakTab 官方版本..." },
            { "Downloading and verifying the complete update. Close this dialog to cancel before installation.", "正在下载并验证完整更新。在安装前关闭此对话框可取消。" },
            { "No newer published SpeakTab update is available. Current version: ", "没有更新的已发布 SpeakTab 更新。当前版本：" },
            { "Updates appear after Eden publishes a newer stable GitHub release with the complete tester ZIP and its SHA256 digest.", "Eden 发布带有完整测试 ZIP 与 SHA256 摘要的新稳定版 GitHub 发布后，更新才会出现。" },
            { " is available. Download size: ", " 有新版本。下载大小：" },
            { " MB.\r\nSave any music edits before installing. The download is verified against GitHub's published SHA256 digest. Installation restarts SpeakTab and keeps a recovery copy. Your music and saved preferences are retained.", " MB。\r\n安装前请保存音乐编辑。下载会对照 GitHub 公布的 SHA256 摘要验证。安装会重启 SpeakTab 并保留一个恢复副本。你的音乐与已保存的偏好都会保留。" },
            { "Could not open the downloads page. Visit ", "无法打开下载页面。请访问 " },
            { " in your browser. ", "（在浏览器中打开）。" },
            { "Manual update from 1.0.67 or earlier: older installed update checks do not recognize public 1.x release tags. Choose Open official downloads, download the latest complete SpeakTab-Windows.zip, extract EVERYTHING into a new folder, and run SpeakTab.exe there. Keep your previous folder as a recovery copy. Its Saved Readings and My Music folders remain there; choose that Saved Readings folder in Settings or copy your private folders after checking the new app. Do not replace only the executable. From 1.0.68 onward, Help > Check for updates recognizes later public 1.x releases.", "从 1.0.67 或更早版本手动更新：较旧的已安装更新检查不识别公开 1.x 发布标签。选择“打开官方下载页”，下载最新的完整 SpeakTab-Windows.zip，解压全部内容到一个新文件夹，并在其中运行 SpeakTab.exe。保留以前的文件夹作为恢复副本。其中的 Saved Readings 与 My Music 文件夹仍在那里；在“设置”中选择那个 Saved Readings 文件夹，或在检查后复制你的私人文件夹。不要只替换可执行文件。从 1.0.68 起，“帮助 > 检查更新”可识别以后的公开 1.x 版本。" },
            { "Update was not installed. Your current app has not been replaced.\r\n", "更新未安装。当前应用未被替换。\r\n" },
            { "Could not check for updates. Your installed app is unchanged.\r\n", "无法检查更新。已安装的应用未变。\r\n" },
            { "Notes and chords", "音符与和弦" },
            { "Playback tuning selector", "播放调弦选择器" },
            { "Changes practice playback only. The preceding Tuning report states whether the source supplies a tuning.", "只改变练习播放。前面的“调弦报告”说明谱面是否提供调弦。" },
            { "Select a reading with Up or Down.", "用上下方向键选择一份读谱。" },
            { "Enter resumes the saved Text reading with its chosen part and reading state. ", "按 Enter 恢复已保存的文本读谱，保持其所选声部与练习状态。" },
            { "Alt+1 opens the linked playable score to choose another part. ", "Alt+1 打开链接的可演奏乐谱以选择另一声部。" },
            { "No linked playable score is available. ", "没有链接的可演奏乐谱。" },
            { "No linked original file was recorded.", "未记录链接的原始文件。" },
            { "Alt+W shows the linked original in its folder. ", "Alt+W 在文件夹中显示链接的原始文件。" },
            { "The linked original is missing from its recorded path. ", "链接的原始文件在其记录路径上找不到了。" },
            { "Alt+T copies that path for locating or transferring it.", "Alt+T 复制该路径以便查找或传输。" },
            { "Teacher voice settings", "教师语音设置" },
            { "ChatGPT speech settings", "ChatGPT 语音设置" },
            { "Speak ChatGPT answers (off: text only)", "朗读 ChatGPT 回答（关闭：仅文本）" },
            { "Speak ChatGPT answers", "朗读 ChatGPT 回答" },
            { "Saved API key is used only for the teacher.", "已保存的 API 密钥只供教师使用。" },
            { "Optional spoken ChatGPT answers use local Windows voice, not the teacher API key.", "可选的 ChatGPT 回答朗读使用本地 Windows 语音，不用教师 API 密钥。" },
            { "Start teacher (F8)", "启动教师 (F8)" },
            { "Start microphone questions (sends on pause)", "开始麦克风提问（暂停时发送）" },
            { "Stop teacher (F9)", "停止教师 (F9)" },
            { "Stop ChatGPT", "停止 ChatGPT" },
            { "Send to teacher", "发送给教师" },
            { "Send (Enter)", "发送 (Enter)" },
            { "Ask AI teacher", "问 AI 教师" },
            { "Ask ChatGPT", "问 ChatGPT" },
            { "Enter sends a typed message to the active AI teacher.", "按 Enter 把输入的消息发送给当前 AI 教师。" },
            { "F5 focuses this written question. Enter sends it.", "F5 聚焦这个文字提问。按 Enter 发送。" },
            { "AI teacher reply", "AI 教师回复" },
            { "ChatGPT answer", "ChatGPT 回答" },
            { "Read the AI teacher reply here. F6 switches to the separate written ChatGPT answer.", "在此阅读 AI 教师的回复。按 F6 切换到单独的 ChatGPT 文字回答。" },
            { "F6 focuses the full written ChatGPT answer.", "F6 聚焦完整的 ChatGPT 文字回答。" },
            { "AI teacher gives spoken conversational music guidance and can run supported app actions. F8 connects its voice service and starts listening; F9 ends the teacher and microphone. Replies remain readable as a transcript. F12 quiets playback announcements only; the teacher stays spoken.", "AI 教师提供语音对话式音乐指导，并可执行支持的应用操作。F8 连接其语音服务并开始监听；F9 结束教师与麦克风。回复仍可作为文字记录阅读。F12 只让播放播报静音；教师保持语音。" },
            { "Ask music questions here. F5 focuses the question; Enter sends; F6 reads the answer. Speak ChatGPT answers enables optional local read-aloud; leave it off for text only. Start microphone questions sends recognized questions after a pause and can restart after replies. Stop ChatGPT ends it.", "在此问音乐问题。F5 聚焦提问；按 Enter 发送；F6 读回答。“朗读 ChatGPT 回答”开启可选的本地朗读；关掉它则仅显示文本。“开始麦克风提问”在停顿后发送识别出的问题，回复后可重启。“停止 ChatGPT”结束它。" },
            { "Put pitch first and use fewer words on each note. From the score, Tab still reads the full Beat attributes. SpeakTab remembers this preference.", "先读音高，每个音符用更少的词。从乐谱按 Tab 仍可读完整拍属性。SpeakTab 会记住此偏好。" },
            { "Identify written hands, staves or separate musical lines. This is useful when reading two-hand piano or independent rhythms. It starts off and is remembered.", "标明谱面上的手、谱表或独立音乐线条。读双手钢琴或独立节奏时有用。默认关闭，会记住。" },
            { "Sounding pitch names the actual octave you hear, like the name of the same note played on a piano. A guitar's low open E sounds E2. Guitar staff octave names that same guitar note E3, one octave higher, as traditional guitar staff notation writes it. As supplied follows the file's pitch labels. This remembered choice changes spoken and Braille labels, not playback.", "实际音高指你听到的真实八度，如同钢琴上同一个音的名字。吉他低音空弦 E 听起来是 E2。吉他谱表八度把同一个吉他音记作 E3，高一个八度，这是传统吉他谱表的写法。按谱面标注则跟随文件的音高标注。这个记住的选择会改变朗读与盲文标注，不改变播放。" },
            { "Use a shorter explanation at Ctrl+3. From the score, Tab still opens Beat attributes. SpeakTab remembers this preference.", "按 Ctrl+3 时用更简短的讲解。从乐谱按 Tab 仍可打开拍属性。SpeakTab 会记住此偏好。" },
            { "Read supplied guitar strings and frets as pairs. The first number is the string, counted from the thinnest as string 1; the second is its fret. 1-0 means string 1 open, 2-3 means string 2 at fret 3, and x means muted. Several pairs at one position sound together. Use Ctrl+3 for the current explanation or Tab from the score for full Beat attributes. SpeakTab remembers this preference.", "把谱面提供的吉他弦与品读作弦品对。第一个数字是弦，从最细的弦算作 1 弦；第二个是品位。1-0 表示 1 弦空弦，2-3 表示 2 弦 3 品，x 表示制音。同一位置的几对同时发声。用 Ctrl+3 读当前讲解，或从乐谱按 Tab 读完整拍属性。SpeakTab 会记住此偏好。" },
            { "Skip bars with no notes during normal navigation. Ctrl+G can still jump to them. The score and its timing are preserved. SpeakTab remembers this preference.", "正常导航时跳过没有音符的小节。Ctrl+G 仍可跳到它们。乐谱与其时值保留不变。SpeakTab 会记住此偏好。" },
            { "Continue to jump past Beat attributes to Musical part when available; otherwise return to the score. This acts once. F3 does the same immediately. Ordinary Tab from the score still opens Beat attributes.", "继续跳过拍属性，到有“乐谱声部”时停下；否则回到乐谱。只生效一次。F3 可立即做同样的事。从乐谱按普通 Tab 仍会打开拍属性。" },
            { "Adjust the current reading. Playback speed is a percentage. Practice tempo is used where there is no written tempo. Instrument sound changes what you hear. Apply uses the choices now. Ctrl+S can save them with a reopenable reading.", "调整当前读谱。播放速度是百分比。练习速度在没有谱面速度时使用。乐器音色改变你听到的声音。“应用”立即使用这些选择。Ctrl+S 可随可重开的读谱保存它们。" },
            { "Set the speed, fallback tempo, steady down-strums and enhanced guitar option for new readings. Tab to Save defaults. A previously saved reading uses its own settings.", "为新的读谱设置速度、备用速度、平稳下扫弦与增强吉他选项。按 Tab 到“保存默认设置”。以前保存的读谱用自己的设置。" },
            { "Copy your saved playback defaults into the score you have open. Use this when you want a saved reading to use those values. Ctrl+S can save the change with the reading.", "把你保存的播放默认值复制到当前打开的乐谱中。想让已保存的读谱用这些值时使用。Ctrl+S 可随读谱保存这一更改。" },
            { "Move the reading position as the music plays. Turn it off to hold your place while listening. SpeakTab remembers this preference.", "音乐播放时移动读谱位置。关掉它可在聆听时保持当前位置。SpeakTab 会记住此偏好。" },
            { "Hear a short preview when you move to a note or chord. Turn it off to navigate quietly. Ctrl+P still starts continuous playback. SpeakTab remembers this preference.", "移动到音符或和弦时听到一段短预览。关掉它可安静导航。Ctrl+P 仍可开始连续播放。SpeakTab 会记住此偏好。" },
            { "Hear four beats before the music so you have time to get ready. SpeakTab remembers this preference.", "音乐开始前先听到四拍预备，让你有时间做好准备。SpeakTab 会记住此偏好。" },
            { "Use SpeakTab's included Airfont 380 Final sound bank when available, with built-in sounds as fallback. Instrument sound Automatic separately follows the score's instrument. Neither choice adds notes or parts. This choice is remembered.", "有 Airfont 380 Final 音色库时使用 SpeakTab 自带的该音色库，没有时用内置音色作为后备。乐器音色“自动”另外跟随乐谱的乐器。两种选择都不增加音符或声部。此选择会被记住。" },
            { "Continue to open a General MIDI SoundFont file with the .sf2 extension. SpeakTab remembers the file's location for next time.", "继续打开一个扩展名为 .sf2 的通用 MIDI SoundFont 文件。SpeakTab 会记住该文件的位置，下次再用。" },
            { "Use SpeakTab's included instrument sounds. For acoustic guitar, Built-in acoustic guitar sound chooses between the SoundFont guitar and SpeakTab's original recording. This changes how existing notes sound; it does not add notes or parts. This choice is remembered.", "使用 SpeakTab 自带的乐器音色。对于原声吉他，“内置原声吉他音色”在 SoundFont 吉他与 SpeakTab 原始录音之间选择。这只改变已有音符的声音，不增加音符或声部。此选择会被记住。" },
            { "Hear acoustic guitar from SpeakTab's built-in SoundFont. Choose Use built-in sounds first; otherwise this guitar choice will not affect playback. It changes sound only, not notes or parts. The choice is remembered.", "用 SpeakTab 内置 SoundFont 听原声吉他。先选“使用内置音色”，否则这个吉他选择不会影响播放。只改变声音，不改变音符或声部。此选择会被记住。" },
            { "Hear SpeakTab's original acoustic guitar recording. Choose Use built-in sounds first; otherwise this guitar choice will not affect playback. It changes sound only, not notes or parts. The choice is remembered.", "听 SpeakTab 原始录音的原声吉他。先选“使用内置音色”，否则这个吉他选择不会影响播放。只改变声音，不改变音符或声部。此选择会被记住。" },
            { "Choose which instruments you hear together. Use Space to check parts, or Tab to All parts, then activate Play checked parts. Ctrl+T chooses the part you read. Ctrl+P pauses and resumes the active mix.", "选择同时听到哪些乐器。用空格勾选声部，或按 Tab 到“全部声部”，然后启用“播放勾选的声部”。Ctrl+T 选择你要读的声部。Ctrl+P 暂停或恢复当前混音。" },
            { "Choose the microphone and review the optional wake phrase for local spoken commands. Help > Voice control phrases lists accepted commands.", "选择本地语音命令的麦克风，并查看可选唤醒词。“帮助 > 语音控制短语”列出接受的命令。" },
            { "Open one AI teacher setup dialog for the masked API key, Remember checkbox, voice, microphone and speech speed. Save applies the setup; Cancel keeps the earlier setup. Ctrl+Shift+K opens this dialog at the key. F8 starts the teacher and F9 ends it.", "在一个 AI 教师设置对话框中设置掩码后的 API 密钥、“记住”复选框、语音、麦克风与语速。“保存”应用设置；“取消”保留先前的设置。Ctrl+Shift+K 在密钥处打开此对话框。F8 启动教师，F9 结束。" },
            { "Choose an optional reference file for the current AI teacher lesson. Ctrl+Alt+F opens the same chooser. This does not start the teacher or its microphone.", "为当前 AI 教师课程选择一份可选参考文件。Ctrl+Alt+F 打开同一个选择器。这不会启动教师或其麦克风。" },
            { "Choose the speaking voice for the optional conversational AI teacher. This is separate from naming the teacher in Teacher profile. Ctrl+Shift+K opens the provider access key; F8 starts the teacher.", "为可选的对话式 AI 教师选择说话语音。这与在“教师简介”中给教师起名是分开的。Ctrl+Shift+K 打开提供方访问密钥；F8 启动教师。" },
            { "Tell the optional AI teacher about your instrument, experience and learning preferences. Complete the profile with the keyboard or spoken interview. AI teacher voice and key setup in this Settings group chooses the voice and microphone. F8 starts the teacher; F9 ends it.", "告诉可选的 AI 教师你的乐器、经验与学习偏好。用键盘或语音访谈完成简介。本设置分组中的 AI 教师语音与密钥设置选择语音与麦克风。F8 启动教师，F9 结束。" },
            { "Choose whether SpeakTab reads written ChatGPT replies aloud. F6 focuses the answer so you can read it with your screen reader or Braille display.", "选择 SpeakTab 是否朗读 ChatGPT 的文字回复。按 F6 聚焦回答，可用读屏软件或盲文显示器阅读。" },
            { "Decide whether to reopen the microphone after a reply when you were already dictating. Leave off to start dictation yourself each time.", "决定在你已在听写时，收到回复后是否重新打开麦克风。关掉它，每次都由你自己开始听写。" },
            { "Choose an available model for written ChatGPT questions. The in-app repair window has its own model choice. Ctrl+Alt+M focuses the written question model.", "为文字 ChatGPT 提问选择可用模型。应用内修复窗口有自己的模型选择。Ctrl+Alt+M 聚焦文字提问的模型。" },
            { "Sign in to your ChatGPT account for written questions and the default in-app score repair option. F4 opens the same connection. The live AI teacher uses a separate API key under Settings > AI teacher.", "登录你的 ChatGPT 帐户，用于文字提问与默认的应用内乐谱修复选项。F4 打开同一个连接。实时 AI 教师在“设置 > AI 教师”下使用单独的 API 密钥。" },
            { "Reload the models available to your connected ChatGPT account. This does not send a question or change the AI teacher.", "重新加载你的 ChatGPT 帐户可用的模型。这不会发送提问，也不会改变 AI 教师。" },
            { "Review the command list and change editable shortcuts. Save the assignments to use them again. Alt+S, then K, then M opens the shortcut editor.", "查看命令列表并更改可编辑的快捷键。保存分配以便下次使用。Alt+S，然后按 K，再按 M，可打开快捷键编辑器。" },
            { "Install SpeakTab's music Braille script for JAWS 2026 or 2027. After setup, reopen SpeakTab. In a lesson, turn on Use computer Braille display if the cells do not display directly. NVDA users can choose their output table without running this JAWS setup.", "为 JAWS 2026 或 2027 安装 SpeakTab 的音乐盲文脚本。设置完成后重新打开 SpeakTab。在课程中，若盲文点位不直接显示，请打开“使用计算机盲文显示”。NVDA 用户无需运行此 JAWS 设置即可选择自己的输出表。" },
            { "Uncheck Show welcome guide at startup to go directly to the Reader on future launches. To read the introduction later, press Alt+S, then W in the Reader; Tab to Open welcome guide now and press Space.", "取消勾选“启动时显示欢迎指南”，以后启动时直接进入读谱器。以后想再读介绍，在读谱器中按 Alt+S，然后按 W；按 Tab 到“现在打开欢迎指南”并按空格。" },
            { "Open or find music, save, export or repair a score and its reading.", "打开或查找音乐，保存、导出或修复乐谱及其读谱。" },
            { "Enter resumes a saved Text reading with its chosen part and practice state. Alt+1 opens the linked playable score when available; the window also shows or copies both file paths.", "按 Enter 恢复一份已保存的文本读谱，保持其所选声部与练习状态。Alt+1 在可用时打开链接的可演奏乐谱；该窗口还会显示或复制两个文件路径。" },
            { "Make an editable composition from the current reading when its notation can be converted.", "在其记谱可以转换时，从当前读谱制作一份可编辑的乐曲。" },
            { "Alt+W brings the same open composition to the front without starting a new score. If no composition is open, use Ctrl+Shift+N for New score.", "Alt+W 把同一个已打开的作曲器带到前台，不开始新乐曲。若没有打开的乐曲，用 Ctrl+Shift+N 新建乐曲。" },
            { "Open a specific song or notation search, a practice example, or import a web address.", "打开指定的歌曲或记谱搜索、练习示例，或导入一个网址。" },
            { "Repair the current score, continue a saved PDF repair, or review repair notes.", "修复当前乐谱、继续已保存的 PDF 修复，或查看修复说明。" },
            { "Start a text reading, paste webpage music, or match copied chord changes to a timed Guitar Pro score.", "开始文本读谱、粘贴网页音乐，或把复制的和弦变化匹配到带时序的 Guitar Pro 乐谱。" },
            { "Ctrl+Shift+A matches copied opening chord changes to a timed six-string Guitar Pro score. Confirmed matches appear as suggestions in the reading.", "Ctrl+Shift+A 把复制的开头和弦变化匹配到一份带时序的六弦 Guitar Pro 乐谱。确认的匹配会作为建议出现在读谱中。" },
            { "Ctrl+S offers reopenable Text for the current chosen part and practice state, or separate Word, Braille, Markdown and HTML reading copies.", "Ctrl+S 为当前所选声部与练习状态提供可重开的文本，或单独的 Word、盲文、Markdown 与 HTML 读谱副本。" },
            { "Alt+F, then L opens Manage reference file. Choose Add reference file for a separate tab, score, chord sheet or lyric sheet that written ChatGPT and the live teacher can compare with the open music.", "Alt+F，然后按 L，打开“管理参考文件”。选择“添加参考文件”，加入一份单独的谱、乐谱、和弦谱或歌词谱，供文字 ChatGPT 与实时教师对照打开的音乐使用。" },
            { "Export MusicXML from a supported Guitar Pro score, playback MIDI or Braille music from MusicXML.", "从支持的 Guitar Pro 乐谱导出 MusicXML、播放 MIDI，或从 MusicXML 导出盲文音乐。" },
            { "Read repair notes for the current file. Escape closes the notes; this action does not dismiss them.", "阅读当前文件的修复说明。按 Esc 关闭说明；此操作不会消除它们。" },
            { "Move through the written score and inspect its source and current position.", "在谱面乐谱中移动，查看其来源与当前位置。" },
            { "Focus the original text or a read-only summary of the opened score.", "聚焦原始文本或打开乐谱的只读摘要。" },
            { "Return focus to the score at the selected musical position.", "回到乐谱中选定的音乐位置并聚焦。" },
            { "Refresh and focus the current explanation text without moving the selected beat.", "刷新并聚焦当前讲解文本，不移动所选拍。" },
            { "Ctrl+4 reads source tuning or states that it is unknown. When unknown on a fretted reading, Tab reaches a user-provided tuning field; text-tab entries can change practice playback. Ctrl+S then Text saves the entry for reopening.", "Ctrl+4 读谱面调弦，或说明调弦未知。在有品读谱上调弦未知时，按 Tab 可到达用户提供的调弦栏；文本谱条目可改变练习播放。Ctrl+S 再按“文本”可保存该条目以便重开。" },
            { "Open the latest reader status message as selectable text.", "把最新的读谱状态消息作为可选文本打开。" },
            { "Jump to supplied bends, slides, trills, vibrato and dynamic changes.", "跳到谱面提供的推弦、滑音、颤音、揉弦与力度变化。" },
            { "Ctrl+Shift+G opens a list of next or previous bends, slides, trills, vibrato and dynamics. Choose one and press Enter. SpeakTab searches the selected structured part, wrapping at its end. If none is found, your place stays the same.", "Ctrl+Shift+G 打开下一个或上一个推弦、滑音、颤音、揉弦与力度的列表。选择一项并按 Enter。SpeakTab 在所选结构化声部中搜索，到末尾会绕回开头。若未找到，你的位置保持不变。" },
            { "Alt+Shift+B opens or refocuses the optional music Braille panel for a MusicXML score. Ctrl+Left and Ctrl+Right show its previous and next measures, including when a connected Braille display emulates those keys. In the Reader, the usual Ctrl+PageUp and Ctrl+PageDown measure commands still work through display keyboard emulation. Braille music reading lessons and checked exercises are available in Guided tutorials under Help.", "Alt+Shift+B 打开或重新聚焦 MusicXML 乐谱的可选音乐盲文面板。Ctrl+左/右显示上一小节与下一小节，包括连接的盲文显示器模拟这些按键时。在读谱器中，常规的 Ctrl+PageUp 与 Ctrl+PageDown 小节命令仍可通过显示器键盘模拟使用。盲文音乐阅读课程与检查式练习见“帮助”下的“引导教程”。" },
            { "Focus a supplied piano staff, move through its notes and rests, or read it through the current measure.", "聚焦谱面提供的钢琴谱表，在其音符与休止符间移动，或读完当前小节。" },
            { "Ctrl+F1 focuses the upper piano staff when the score supplies it. The selected musical position stays in place when that staff has a note or written rest there; otherwise SpeakTab finds its nearest supplied event.", "Ctrl+F1 在乐谱提供时聚焦上方钢琴谱表。该谱表在该处有音符或书面休止符时，所选音乐位置保持不动；否则 SpeakTab 找到其最近的谱面事件。" },
            { "Ctrl+F2 focuses the lower piano staff when the score supplies it. The selected musical position stays in place when that staff has a note or written rest there; otherwise SpeakTab finds its nearest supplied event.", "Ctrl+F2 在乐谱提供时聚焦下方钢琴谱表。该谱表在该处有音符或书面休止符时，所选音乐位置保持不动；否则 SpeakTab 找到其最近的谱面事件。" },
            { "Ctrl+Alt+PageUp moves to the previous supplied note or written rest on the selected piano staff, leaving other staves out. At the beginning of that staff, your place does not change.", "Ctrl+Alt+PageUp 移到所选钢琴谱表上前一个谱面音符或书面休止符，不包括其他谱表。到该谱表开头时，你的位置不变。" },
            { "Ctrl+Alt+PageDown moves to the next supplied note or written rest on the selected piano staff, leaving other staves out. At the end of that staff, your place does not change.", "Ctrl+Alt+PageDown 移到所选钢琴谱表上下一个谱面音符或书面休止符，不包括其他谱表。到该谱表末尾时，你的位置不变。" },
            { "Read the current location or selected music details in Reader status. The next and previous measure or chord reports move before describing the new position.", "在读谱状态中读当前位置或选定的音乐细节。下一小节与上一小节、下一个与上一个和弦的报告会先移动，再描述新位置。" },
            { "Jump among section labels actually supplied by the score.", "在乐谱实际提供的段落标注之间跳转。" },
            { "Read patterns and strokes supplied by the score, including uncertain timing notices.", "读乐谱提供的拨弦方式与扫弦，包括不确定时值的提示。" },
            { "Press F11 for the selected measure, beat and musical part without moving through the score. Alt+Shift+P remains available.", "按 F11 读所选小节、拍与乐器声部，不在乐谱中移动。Alt+Shift+P 仍可用。" },
            { "Move to the next measure, then report it in the current reading style in Reader status. Ordinary Next measure keeps focus in the score.", "移到下一小节，然后在读谱状态中按当前读谱方式报告。普通的“下一小节”让焦点留在乐谱中。" },
            { "Move to the previous measure, then report it in the current reading style in Reader status. Ordinary Previous measure keeps focus in the score.", "移到上一小节，然后在读谱状态中按当前读谱方式报告。普通的“上一小节”让焦点留在乐谱中。" },
            { "Move to the next chord change, then report it in the current reading style in Reader status. Ordinary Next chord change keeps focus in the score.", "移到下一个和弦变化处，然后在读谱状态中按当前读谱方式报告。普通的“下一个和弦变化”让焦点留在乐谱中。" },
            { "Move to the previous chord change, then report it in the current reading style in Reader status. Ordinary Previous chord change keeps focus in the score.", "移到上一个和弦变化处，然后在读谱状态中按当前读谱方式报告。普通的“上一个和弦变化”让焦点留在乐谱中。" },
            { "Press Ctrl+F11 for the written or practice tempo at the selected position and the effective BPM after playback speed.", "按 Ctrl+F11 读所选位置的谱面或练习速度，以及按播放速度换算后的实际 BPM。" },
            { "Start, pause and stop music, or choose how it sounds.", "开始、暂停与停止音乐，或选择它的声音。" },
            { "Start the normal reading or pause and resume the active playback mix.", "开始正常读谱，或暂停并恢复当前播放混音。" },
            { "Report the current music playback speed as a percentage. Default shortcut: Ctrl+Shift+F11; if customized, use the shortcut shown with this action.", "按百分比报告当前音乐播放速度。默认快捷键：Ctrl+Shift+F11；若已自定义，用此操作旁显示的快捷键。" },
            { "Start the instrument mix chosen in Playback parts. If no mix has been chosen, the part chooser opens first. Default shortcut: Ctrl+Shift+M; if customized, use the shortcut shown with this action. Ctrl+P pauses or resumes it while active.", "开始在“播放声部”中选择的乐器混音。若尚未选择混音，先打开声部选择器。默认快捷键：Ctrl+Shift+M；若已自定义，用此操作旁显示的快捷键。播放时 Ctrl+P 暂停或恢复。" },
            { "Loop passages, keep bookmarks and reminders, and review practice aids.", "循环段落、保留书签与提醒，并查看练习辅助。" },
            { "Report source coverage, missing music and uncertain details without changing the score. Alt+Shift+I opens it directly.", "报告来源覆盖、缺失音乐与不确定细节，不改变乐谱。Alt+Shift+I 直接打开。" },
            { "Remember the current musical place in the saved reading.", "记住已保存读谱中的当前音乐位置。" },
            { "Report the current automatic loop speed and progression without changing it.", "报告当前自动循环速度与提速进度，不改变它。" },
            { "Stop future automatic speed increases while the current loop and playback keep running at the present speed. Default shortcut: Ctrl+Shift+8; if customized, use the shortcut shown with this action.", "停止以后的自动提速，当前循环与播放保持现有速度继续。默认快捷键：Ctrl+Shift+8；若已自定义，用此操作旁显示的快捷键。" },
            { "Open written questions, read answers and control their audio. Account and model settings are under Settings > ChatGPT.", "打开文字提问、阅读回答并控制其音频。帐户与模型设置在“设置 > ChatGPT”下。" },
            { "Open the typed question and written answer tab. If that tab is already open, return to the score. Ctrl+Shift+C does the same.", "打开文字提问与书面回答标签页。若该标签页已打开，则回到乐谱。Ctrl+Shift+C 作用相同。" },
            { "Focus the typed question. Press Enter from that field to send it. F5 does the same.", "聚焦文字提问。在该栏中按 Enter 发送。F5 作用相同。" },
            { "Focus the full written answer after it arrives. F6 does the same.", "在回答到达后聚焦完整书面回答。F6 作用相同。" },
            { "Read the current ChatGPT account connection for written questions. Ctrl+Alt+C does the same.", "阅读文字提问用的当前 ChatGPT 帐户连接。Ctrl+Alt+C 作用相同。" },
            { "Stop written ChatGPT answer audio temporarily without changing the saved read-aloud choice.", "暂时停止 ChatGPT 文字回答的音频，不改变已保存的朗读选择。" },
            { "Allow written ChatGPT answer audio again when read-aloud is enabled.", "在朗读已开启时，重新允许 ChatGPT 文字回答的音频。" },
            { "Replay the last written ChatGPT answer when one is available. F7 replays the answer in the selected conversation.", "在有上一个 ChatGPT 文字回答时重播。F7 在所选对话中重播回答。" },
            { "Start or stop the separate live teacher and check its status. Setup is under Settings > AI teacher.", "启动或停止单独的实时教师并检查其状态。设置在“设置 > AI 教师”下。" },
            { "Start the live AI teacher and its microphone. F8 does the same; the teacher needs its own API key.", "启动实时 AI 教师及其麦克风。F8 作用相同；教师需要自己的 API 密钥。" },
            { "End the live AI teacher and stop its microphone. F9 does the same.", "结束实时 AI 教师并停止其麦克风。F9 作用相同。" },
            { "Focus the AI teacher status. Ctrl+Alt+I reads the status in the selected conversation.", "聚焦 AI 教师状态。Ctrl+Alt+I 在所选对话中读状态。" },
            { "Play a short teacher-voice sample without starting its microphone. Ctrl+Alt+T tests the selected conversation voice.", "播放一段简短的教师语音样本，不启动其麦克风。Ctrl+Alt+T 测试所选对话的语音。" },
            { "Start or stop local spoken app commands, or open their microphone window. Local setup is under Settings > Voice control.", "启动或停止本地语音应用命令，或打开其麦克风窗口。本地设置在“设置 > 语音控制”下。" },
            { "Start or stop the local spoken-command microphone. Ctrl+Alt+L does the same; no AI account is needed.", "启动或停止本地语音命令麦克风。Ctrl+Alt+L 作用相同；无需 AI 帐户。" },
            { "Open local spoken-command controls and microphone status without starting listening.", "打开本地语音命令控制与麦克风状态，不开始监听。" },
            { "Quiet or restore automatic music playback announcements without changing music, ChatGPT or the AI teacher. F12 does the same.", "静音或恢复自动音乐播放播报，不改变音乐、ChatGPT 或 AI 教师。F12 作用相同。" },
            { "Choose reading, playback, ChatGPT, AI teacher, local Voice control and keyboard settings in separate groups.", "在各自的分组中选择阅读、播放、ChatGPT、AI 教师、本地语音控制与键盘设置。" },
            { "Connect the account, choose a written-answer model and set written ChatGPT speech or dictation preferences.", "连接帐户、选择文字回答模型，并设置文字 ChatGPT 语音或听写偏好。" },
            { "Set the live teacher key, Remember choice, voice and microphone in one Save or Cancel dialog; manage its profile and lesson reference.", "在一个“保存”或“取消”对话框中设置实时教师密钥、“记住”选择、语音与麦克风；管理其简介与课程参考。" },
            { "Ctrl+Alt+F opens the same Add reference file picker as File > Manage reference file. It accepts a separate tab, score, chord or lyric file for comparison.", "Ctrl+Alt+F 打开与“文件 > 管理参考文件”相同的“添加参考文件”选择器。接受一份单独的谱、乐谱、和弦或歌词文件供对照。" },
            { "Configure the local spoken-command microphone and wake phrase.", "配置本地语音命令麦克风与唤醒词。" },
            { "Customize optional keyboard shortcut assignments. Basic Windows commands keep their assigned keys.", "自定义可选键盘快捷键分配。基本 Windows 命令保持原有按键。" },
            { "Inspect the current saved file path or choose where new readings are stored.", "查看当前已保存文件的路径，或选择新读谱的保存位置。" },
            { "Focus the path of the current saved reading when one is available. Ctrl+5 opens it directly.", "在有当前已保存读谱时聚焦其路径。Ctrl+5 直接打开。" },
            { "Choose the default starting folder for new Text saves. Save reading can use another location, and My readings lists those saved files too.", "选择新文本保存的默认起始文件夹。“保存读谱”可用其他位置，“我的读谱”也会列出那些已保存的文件。" },
            { "Open tutorials, keyboard references, the command finder, the Braille course, updates and bug reporting.", "打开教程、键盘参考、命令查找、盲文课程、更新与问题报告。" },
            { "Read focused-control help or open the complete keyboard reference.", "阅读聚焦控件的帮助，或打开完整键盘参考。" },
            { "List the supported local spoken app commands without starting listening. Ctrl+Shift+X does the same.", "列出支持的本地语音应用命令，不开始监听。Ctrl+Shift+X 作用相同。" },
            { "Open written reading and composing lessons in one list. The same window has separate buttons for Braille music reading lessons, Braille music checked exercises, and general Checked practice exercises.", "在一个列表中打开文字阅读与作曲课程。同一窗口还有盲文音乐阅读课程、盲文音乐检查式练习与通用检查式练习各自独立的按钮。" },
            { "Check the current SpeakTab release and review an available update before installing.", "检查当前 SpeakTab 版本，并在安装前查看可用更新。" },
            { "Prepare a problem report for review before sending it.", "准备一份问题报告，发送前先检查。" },
            { "Ctrl+Shift+A matches copied opening chord changes to a timed six-string Guitar Pro score.", "Ctrl+Shift+A 把复制的开头和弦变化匹配到一份带时序的六弦 Guitar Pro 乐谱。" },
            { "Confirmed matches appear as suggestions in the reading.", "确认的匹配会作为建议出现在读谱中。" },
            { "Alt+F, then L opens Manage reference file.", "Alt+F，然后按 L，打开“管理参考文件”。" },
            { "Choose Add reference file for a separate tab, score, chord sheet or lyric sheet that written ChatGPT and the live teacher can compare with the open music.", "选择“添加参考文件”，加入一份单独的谱、乐谱、和弦谱或歌词谱，供文字 ChatGPT 与实时教师对照打开的音乐使用。" },
            { "Ctrl+Alt+F opens the same Add reference file picker as File > Manage reference file.", "Ctrl+Alt+F 打开与“文件 > 管理参考文件”相同的“添加参考文件”选择器。" },
            { "It accepts a separate tab, score, chord or lyric file for comparison.", "它接受一份单独的谱、乐谱、和弦或歌词文件供对照。" },
            { "SpeakTab keyboard shortcut settings", "SpeakTab 键盘快捷键设置" },
            { "Basic shortcuts stay assigned. The added reader defaults can be changed or cleared. Find an action, choose it with arrows, Tab to New shortcut and press your key combination. Tab to Assign. Save and close keeps changes; Cancel discards them. SpeakTab checks its own keys, but cannot detect your JAWS, NVDA or Windows custom keys. If another program uses your key, choose a different one.", "基本快捷键保持不变。附加的读谱默认键可以更改或清除。先找到一个动作，用方向键选中，Tab 到“新快捷键”并按下你的组合键，再 Tab 到“分配”。“保存并关闭”保留更改；“取消”放弃更改。SpeakTab 只检查自己的键，无法检测你的 JAWS、NVDA 或 Windows 自定义键。如果别的程序占用了你的键，请换一个。" },
            { "Find an action to customize", "查找要自定义的动作" },
            { "Actions and assigned keyboard shortcuts", "动作与已分配的键盘快捷键" },
            { "New shortcut:", "新快捷键：" },
            { "New shortcut", "新快捷键" },
            { "Assign", "分配(&A)" },
            { "Assign shortcut, Alt A", "分配快捷键，Alt A" },
            { "Clear selected shortcut", "清除所选快捷键(&L)" },
            { "Clear selected optional shortcut, Alt C", "清除所选可选快捷键，Alt L" },
            { "Restore optional defaults", "恢复可选默认设置(&D)" },
            { "Restore optional default shortcuts, Alt R", "恢复可选默认快捷键，Alt D" },
            { "Save and close", "保存并关闭(&S)" },
            { "Save shortcuts and close, Alt S", "保存快捷键并关闭，Alt S" },
            { "Cancel shortcut changes", "取消快捷键更改" },
            { "Shortcut assignment result", "快捷键分配结果" },
            { "Your keyboard shortcuts are saved. Basic keys are unchanged. Use Ctrl+2 to return to the score.", "你的键盘快捷键已保存。基本键不变。用 Ctrl+2 回到乐谱。" },
            { "No matching actions.", "没有匹配的动作。" },
            { "Basic shortcut remains ", "基本快捷键仍为 " },
            { ". Choose another action to add your own key.", "。请选择另一个动作来添加你自己的键。" },
            { ". Current shortcut: ", "。当前快捷键：" },
            { "Press the desired combination in New shortcut first.", "请先在“新快捷键”里按下想要的组合键。" },
            { "Assigned ", "已分配 " },
            { " to ", " 给 " },
            { ". Save and close to keep it.", "。请“保存并关闭”以保留。" },
            { "Shortcut cleared. Save and close to keep this change.", "快捷键已清除。请“保存并关闭”以保留此更改。" },
            { "Optional default shortcuts are restored. Basic keys remain. Save and close to keep this reset, or Cancel to discard it.", "可选默认快捷键已恢复。基本键不变。请“保存并关闭”以保留此次重置，或“取消”放弃。" },
            { "Shortcuts were not saved. ", "快捷键未保存。" },
            { "This old command was retired. Use its current Settings or Help control instead.", "这个旧命令已退役。请改用当前的“设置”或“帮助”控件。" },
            { "This basic shortcut stays assigned. Choose an action marked Unassigned or Your shortcut.", "这个基本快捷键保持不变。请选择标为“未分配”或“你的快捷键”的动作。" },
            { "Choose Ctrl or Alt with another key, or a function key. Menu, dialog, Windows, Insert and Caps Lock keys stay available for Windows and screen readers.", "请选择 Ctrl 或 Alt 加另一个键，或一个功能键。菜单、对话框、Windows、Insert 与 Caps Lock 键留给 Windows 与读屏软件使用。" },
            { "That key is reserved for existing reading or text-editing behavior. Choose another key.", "该键已保留给现有的读谱或文本编辑功能。请选择另一个键。" },
            { "Already assigned to ", "已分配给 " },
            { ". Clear that optional assignment first, or choose another key.", "。请先清除那个可选分配，或选择另一个键。" },
            { "Retired: ", "已退役：" },
            { " (use Settings or Help)", "（请改用“设置”或“帮助”）" },
            { "Browser page requested", "浏览器页面请求" },
            { "Windows was asked to open this address. Use Alt+Tab to reach your browser. If no page opened, copy the address below into your browser. For results inside SpeakTab, use Search with AI.", "Windows 要求打开这个地址。请用 Alt+Tab 切换到浏览器。如果没有打开页面，请把下面的地址复制到浏览器里。要在 SpeakTab 内找结果，请用 AI 搜索。" },
            { "Requested browser address", "请求的浏览器地址" },
            { "Copy address", "复制地址" },
            { "Address copied", "地址已复制" },
            { "Return to results", "返回结果(&T)" },
            { "AI song search", "AI 歌曲搜索" },
            { "AI searches the web and returns source pages to your results list. Select a result there and choose Download and open. This uses your connected AI account; web search availability depends on the selected model and account.", "AI 会搜索网络并把来源页面返回到你的结果列表。在那里选一个结果，再选择“下载并打开”。这会使用你已连接的 AI 账号；网络搜索是否可用取决于所选模型与账号。" },
            { "Song or artist to find:", "要找的歌曲或艺术家：" },
            { "AI song or artist search", "AI 歌曲或艺术家搜索" },
            { "AI connection", "AI 连接" },
            { "ChatGPT connection", "ChatGPT 连接" },
            { "My OpenAI API key", "我的 OpenAI API 密钥" },
            { "Connect ChatGPT for AI song search", "为 AI 歌曲搜索连接 ChatGPT" },
            { "API key, if used:", "API 密钥（如使用）：" },
            { "OpenAI API key for this search session only", "仅本次搜索会话的 OpenAI API 密钥" },
            { "Model:", "模型：" },
            { "Model for AI song search", "AI 歌曲搜索的模型" },
            { "AI song search progress and errors", "AI 歌曲搜索进度与错误" },
            { "Search with AI", "AI 搜索(&S)" },
            { "Search live sources with AI and return a list", "用 AI 搜索实时来源并返回列表" },
            { "Connect ChatGPT, or choose your API key. Your existing reader connection is reused when available.", "请连接 ChatGPT，或选择你的 API 密钥。已有的读谱器连接在可用时会被复用。" },
            { "Complete sign-in in your browser, then return here.", "请在浏览器里完成登录，然后回到这里。" },
            { "Could not connect. ", "无法连接。" },
            { "Loading models for the connected ChatGPT account.", "正在加载已连接 ChatGPT 账号的模型。" },
            { "Connected. Choose a model and Search with AI.", "已连接。请选择一个模型，然后用 AI 搜索。" },
            { "No models were returned. Reconnect or use an API key.", "没有返回模型。请重新连接或使用 API 密钥。" },
            { "Could not load models. ", "无法加载模型。" },
            { "Enter a song or artist.", "请输入一首歌或一位艺术家。" },
            { "Connect ChatGPT and select a model first.", "请先连接 ChatGPT 并选择一个模型。" },
            { "Enter your API key first.", "请先输入你的 API 密钥。" },
            { "Searching music sources with AI.", "正在用 AI 搜索音乐来源。" },
            { "AI returned no usable, sourced page links. Try a song title or another model. Nothing was downloaded.", "AI 没有返回可用的、有来源的页面链接。请试试歌名或换个模型。什么都没下载。" },
            { "Search cancelled or timed out. Nothing was downloaded.", "搜索已取消或超时。什么都没下载。" },
            { "AI web search could not complete. ", "AI 网络搜索无法完成。" },
            { "\r\nIf web search is unavailable for this account/model, choose another available model or use a source page. Nothing was downloaded.", "\r\n如果此账号或模型不支持网络搜索，请选择另一个可用模型或使用来源页面。什么都没下载。" },
            { "Choose the music to save", "选择要保存的音乐" },
            { "Downloadable file links found on the source page", "来源页面上找到的可下载文件链接" },
            { "Download selected file", "下载所选文件(&D)" },
            { "No readable chart text was found on this page. ", "本页没有找到可读的谱文本。" },
            { "Page text checked: ", "已检查页面文本：" },
            { ". ", "。" },
            { "No picking or strumming pattern was found. ", "没有找到拨弦或扫弦节奏型。" },
            { "Choose a linked file, or save the checked page text when available. Linked files are checked separately.", "请选择一个链接文件，或在可用时保存已检查的页面文本。链接文件会单独检查。" },
            { "Save ", "保存 " },
            { "page text", "页面文本" },
            { "Choose another way to get this song", "选择获取这首歌的另一方式" },
            { "Download problem and recovery options", "下载问题与恢复选项" },
            { "No file was saved. This result is marked as failed. You can select another result, ask AI for different links, or open the source page. If the browser shows selectable notation, copy it and use Paste copied tab in the reader.", "没有保存文件。此结果已标记为失败。你可以选择另一个结果、请 AI 找不同的链接，或打开来源页面。如果浏览器显示可选择的记谱，请复制它并在读谱器里使用“粘贴复制的谱”。" },
            { "Select next result", "选择下一个结果(&X)" },
            { "Find other sources with AI", "用 AI 查找其他来源(&O)" },
            { "Open source page", "打开来源页面(&G)" },
            { "Paste page text", "粘贴页面文本(&K)" },
            { "Repair music with AI in SpeakTab", "在 SpeakTab 里用 AI 修谱" },
            { "You can repair a PDF with ChatGPT inside SpeakTab. If it takes too long, use the prepared prompts on the ChatGPT website; that may be quicker. After a first pass, follow its next steps. In this repair window, F8 focuses your correction message. In the main reader, F8 starts the AI teacher. Editing the initial request below starts a separate repair.", "你可以在 SpeakTab 内用 ChatGPT 修 PDF。如果太慢，可以用 ChatGPT 网站上准备好的提示词，那可能更快。第一遍之后，按它的下一步继续。在这个修复窗口里，F8 聚焦你的修正消息。在主读谱器里，F8 启动 AI 教师。编辑下面的初始请求会开始一次单独的修复。" },
            { "Music file to repair", "要修复的音乐文件" },
            { "Choose file", "选择文件(&X)" },
            { "Choose a file needing repair", "选择需要修复的文件" },
            { "Assistant:", "助手：" },
            { "Repair assistant", "修复助手" },
            { "ChatGPT saved connection", "ChatGPT 已保存连接" },
            { "Claude API key", "Claude API 密钥" },
            { "OpenAI API key", "OpenAI API 密钥" },
            { "Repair model", "修复模型" },
            { "Effort:", "工作量：" },
            { "Repair reasoning effort", "修复推理工作量" },
            { "Model default", "模型默认" },
            { "Load models", "加载模型(&M)" },
            { "Connect or reconnect ChatGPT", "连接或重新连接 ChatGPT(&L)" },
            { "Model, effort and cost guidance", "模型、工作量与费用指南" },
            { "Choose model and effort", "选择模型与工作量" },
            { "For an accuracy-first music PDF, GPT-6.1 Sol with High effort is a suggested starting point, not a music-transcription benchmark. Clear chord sheets or straightforward text can start at Medium. Low may suit simple text cleanup; use it cautiously for music. Extra high and Maximum can take longer and use more allowance without guaranteeing more accurate notes. Reserve those settings or a stronger available model for difficult passages. Model default leaves effort to the selected model. Explicit effort choices here are available for GPT-6.1 Sol; other models retain their defaults.\r\n\r\nChatGPT saved connection uses your account's available plan allowance and credits. OpenAI API key and Claude API key modes use their separate provider billing or credits. An API key alone does not improve accuracy. The ChatGPT website uses its own signed-in session; paste the prepared request and attach the original there, then download and open returned music yourself. It can help with an interactive investigation of difficult passages.\r\n\r\nBegin with a short representative passage and review its result before committing a long score to a costly or slow setting. Keep the original and read reported coverage. Higher effort is not proof of correct music. Current prices, limits and model availability depend on the chosen account and provider.", "对于以准确为先的音乐 PDF，建议从 GPT-6.1 Sol 加“高”工作量起步，这不是音乐转录基准。清晰的和弦谱或简单的文本可以从“中”起步。“低”适合简单的文本清理，用于音乐时请谨慎。“超高”与“最大”可能更慢、更耗额度，但不保证音符更准确。请把这些设置或更强的可用模型留给困难的段落。“模型默认”把工作量交给所选模型。这里的显式工作量选项适用于 GPT-6.1 Sol；其他模型保留各自的默认值。\r\n\r\nChatGPT 已保存连接使用你账号的可用套餐额度与积分。OpenAI API 密钥与 Claude API 密钥模式使用各自提供方的计费或积分。光有 API 密钥并不能提高准确度。ChatGPT 网站使用它自己登录的会话；请在那里粘贴准备好的请求并附上原文件，然后自行下载并打开返回的音乐。它可以帮助对困难段落做交互式排查。\r\n\r\n请先从一段有代表性的短段落开始，检查结果，再把长谱交给昂贵或缓慢的设置。保留原文件并阅读报告的覆盖范围。更高的工作量不是音乐正确的证明。当前价格、限额与模型可用性取决于所选账号与提供方。" },
            { " API key for this session, or choose ChatGPT and sign in.", " 本会话 API 密钥，或选择 ChatGPT 并登录。" },
            { " Press F4 here to connect or load models. Your composition is kept.", " 请在此按 F4 连接或加载模型。你的作曲已保留。" },
            { " Say ", " 说 " },
            { " You can choose Offline built-in answers or your own API key mode.", " 你可以选择离线内置答案，或你自己的 API 密钥模式。" },
            { " You can still use offline answers or sign in again.", " 你仍可使用离线答案或重新登录。" },
            { " instrument tracks in this Guitar Pro file. Choose the musical part you want to read.", " 个乐器声部，来自这份 Guitar Pro 文件。请选择要读的乐谱声部。" },
            { " is unavailable in the current reader state.", " 在当前读谱状态下不可用。" },
            { " or use this button to turn the microphone off.", " 或用此按钮关闭麦克风。" },
            { " readable musical parts. ", " 个可读乐谱声部。" },
            { " readable musical parts. Supplied staves, voices and rests remain in each reading.", " 个可读乐谱声部。各声部的谱表、声部与休止符都保留在读谱中。" },
            { " written chord markings. The reader announces those chord changes at their scored beats, along with the supplied notation.", " 个书面和弦标记。读谱器会在它们谱面所在的拍子上播报这些和弦变化，并附带提供的记谱。" },
            { ". Ctrl+E continues entry.", "。按 Ctrl+E 继续输入。" },
            { ". Ctrl+K, type Braille, then Down Arrow and Enter to continue.", "。按 Ctrl+K，输入盲文，然后按向下方向键和 Enter 继续。" },
            { ". Read the text below. Ctrl+A selects it; Ctrl+C copies it. Escape closes this window.", "。请阅读下面的文字。Ctrl+A 全选；Ctrl+C 复制。按 Esc 关闭此窗口。" },
            { ". Save project keeps the editable working copy. Only applied changes were exported.", "。“保存工程”保留可编辑的工作副本。仅导出了已应用的更改。" },
            { ". Transcript retained.", "。逐字稿已保留。" },
            { "Alt+Right Arrow moves directly to the next written or inferred chord change, skipping a held continuation. Alt+Left Arrow moves back. These keys work throughout the main reader without opening a menu. Ctrl+2 returns to the music list.", "Alt+右方向键直接跳到下一个书面或推断的和弦变化处，跳过保持的延续音。Alt+左方向键返回。这些键在主读谱器中随处可用，无需打开菜单。Ctrl+2 返回音乐列表。" },
            { "Answer ready", "答案已就绪" },
            { "Asking. Please wait.", "正在提问，请稍候。" },
            { "Changes applied. Undo remains available.", "更改已应用。仍可撤销。" },
            { "ChatGPT plan connection could not be completed. ", "ChatGPT 套餐连接无法完成。" },
            { "ChatGPT question and unfinished reply restored. F6 reads the question; F5 answers it. Enter sends your reply.", "ChatGPT 问题与未完成的回复已恢复。按 F6 读问题；按 F5 回答。按 Enter 发送你的回复。" },
            { "Choose a named Percussion sound and a Duration, then Enter records one hit. To play several sounds together, use Add this percussion sound to simultaneous hits for each sound, then Enter once. The Chord notes box lists their sound names. These are unpitched sounds, so no pitch letter or octave is required.", "选择一个具名的打击乐音色和一个时值，然后按 Enter 记录一次敲击。要同时演奏多个声音，请对每个声音使用“将此打击乐音色加入同时发声”，然后按一次 Enter。“和弦音符”框列出它们的音色名。这些是无音高声音，因此不需要音高字母或八度。" },
            { "Choose a part with Up or Down Arrow and press Enter. Escape cancels opening.", "用上/下方向键选择声部，按 Enter。按 Esc 取消打开。" },
            { "Choose one to read.", "请选择一个来读。" },
            { "Command replies use your screen reader.", "命令回复使用你的读屏软件。" },
            { "Could not load ChatGPT models. ", "无法加载 ChatGPT 模型。" },
            { "Could not perform that command. ", "无法执行该命令。" },
            { "Dictation ended; transcript retained.", "听写已结束；逐字稿已保留。" },
            { "Dictation stopped. Review the transcript, then preview or interpret it.", "听写已停止。请检查逐字稿，然后预览或解读它。" },
            { "Dictation stopped: ", "听写已停止：" },
            { "Editable copy open. Ctrl+S saves a separate score project. Ctrl+2 returns to the original reading.", "可编辑副本已打开。按 Ctrl+S 保存为单独的乐谱工程。按 Ctrl+2 返回原读谱。" },
            { "Enter the OpenAI model ID for your API account.", "请输入你 API 账号的 OpenAI 模型 ID。" },
            { "Enter your ", "请输入你的 " },
            { "Export MusicXML", "导出 MusicXML" },
            { "Export all parts as MusicXML", "将全部声部导出为 MusicXML" },
            { "Exported all parts to ", "全部声部已导出到 " },
            { "Keyboard: ", "键盘：" },
            { "Listening. Pause between phrases. Choose Stop dictation, review the words, then Preview or Interpret.", "正在聆听。请在短语之间停顿。选择“停止听写”，检查文字，然后预览或解读。" },
            { "Loading models available on the saved ChatGPT connection.", "正在加载已保存 ChatGPT 连接上的可用模型。" },
            { "Loading models from Anthropic.", "正在从 Anthropic 加载模型。" },
            { "Location: ", "位置：" },
            { "Lyrics only for the selected beat or chord. Focus moves to Reader status with the full supplied lyric text, without notes or strings. Read with screen-reader text commands or Braille; Ctrl+2 returns to the same music position. A message says when no words are supplied here.", "仅显示所选拍或和弦的歌词。焦点移到“读谱状态”，显示完整提供的歌词文本，不含音符或弦。请用读屏软件的文本命令或盲文阅读；按 Ctrl+2 返回同一音乐位置。如果此处未提供歌词，会有消息说明。" },
            { "Models loaded. Choose a model with Ctrl+Alt+M, then Interpret with ChatGPT. No music has been sent.", "模型已加载。请用 Ctrl+Alt+M 选择模型，然后用 ChatGPT 解读。尚未发送音乐。" },
            { "New score created. Set its meter, key signature, tempo and length with Score settings.", "新乐谱已创建。请用“乐谱设置”设定它的拍号、调号、速度与长度。" },
            { "No matching command. Try an action, menu name, or key such as Ctrl+P.", "没有匹配的命令。请尝试一个动作、菜单名或按键，如 Ctrl+P。" },
            { "Notes applied. Next note: ", "音符已应用。下一个音符：" },
            { "Playback and dictation stopped; any pending interpretation is cancelling.", "播放与听写已停止；任何待处理的解读正在取消。" },
            { "Playback preparation stopped.", "播放准备已停止。" },
            { "Playing the proposal. Apply is still a separate action.", "正在播放建议。应用仍是单独的操作。" },
            { "Playing the selected measures. Stop or Escape ends playback. Vocal sound is wordless; written lyrics remain in the score.", "正在播放所选小节。按停止或 Esc 结束播放。人声是无词的；书面歌词仍保留在乐谱中。" },
            { "Preparing the proposed score; changes are still not applied.", "正在准备建议的乐谱；更改尚未应用。" },
            { "Preparing the selected score measures.", "正在准备所选乐谱小节。" },
            { "Press Continue with ChatGPT and authorize this app in your system browser first.", "请先按“继续使用 ChatGPT”，并在系统浏览器中授权此应用。" },
            { "Press Enter or Run selected command to choose this menu action.", "按 Enter 或“运行所选命令”选择此菜单动作。" },
            { "Preview the changed Braille entry again.", "请再次预览更改后的盲文输入。" },
            { "Project and unfinished notes reopened. Ctrl+E continues your note entry.", "工程与未完成的音符已重新打开。按 Ctrl+E 继续输入音符。" },
            { "Project reopened with your unfinished description. Continue on Enter music.", "工程已重新打开，带有你未完成的描述。请在“输入音乐”处继续。" },
            { "Project reopened. Choose Enter music or Ctrl+E to continue.", "工程已重新打开。请选择“输入音乐”或按 Ctrl+E 继续。" },
            { "Proposed changes discarded. Your score is unchanged.", "建议的更改已放弃。你的乐谱未更改。" },
            { "Redid the last change.", "已重做上次更改。" },
            { "Save editable score project", "保存可编辑乐谱工程" },
            { "Saved project, description and unfinished entry: ", "已保存工程、描述与未完成输入：" },
            { "Start dictation", "开始听写" },
            { "Start listening", "开始监听(&S)" },
            { "Stop dictation", "停止听写" },
            { "Stop listening", "停止监听(&S)" },
            { "Stop the current interpretation or playback preparation first.", "请先停止当前解读或播放准备。" },
            { "The AI request timed out. Your chart is still open. Try again or choose another provider.", "AI 请求超时。你的谱表仍打开着。请重试或选择另一个提供方。" },
            { "The AI returned no answer.", "AI 未返回答案。" },
            { "The description changed. Preview it again before applying.", "描述已更改。请在应用前再次预览。" },
            { "The menu route is available from the SpeakTab reader.", "该菜单路径可在 SpeakTab 读谱器中使用。" },
            { "These changes are proposed, not applied. Review them or hear the proposal, then choose Apply or Discard.", "这些更改只是建议，尚未应用。请检查或试听建议，然后选择“应用”或“放弃”。" },
            { "This key works in the named control or dialog; use it there.", "此键在指定的控件或对话框中有效；请在那里使用它。" },
            { "This part has ", "本声部有 " },
            { "This part has no written chord names. The reader can describe its notes, rests, beats and supplied strings or frets, but cannot give dependable change-to-chord announcements from this score. For chord changes, open a chord sheet with named chords.", "本声部没有书面和弦名。读谱器可以描述它的音符、休止符、拍子以及提供的弦或品，但无法根据这份乐谱给出可靠的换和弦播报。如需和弦变化，请打开一份带和弦名的和弦谱。" },
            { "This score has ", "本乐谱有 " },
            { "Type a question first.", "请先输入问题。" },
            { "Undid the last applied change.", "已撤销上次应用的更改。" },
            { "Use Start listening or Ctrl+Alt+L to restart.", "请用“开始监听”或 Ctrl+Alt+L 重新启动。" },
            { "Use the menu keys below.", "请使用下面的菜单键。" },
            { "Voice control is listening for supported spoken commands. ", "语音控制正在监听支持的语音命令。" },
            { "Voice control listening ended. ", "语音控制监听已结束。" },
            { "Voice control off.", "语音控制已关闭。" },
            { "Voice control off. Use Ctrl+Alt+L or Start listening to turn it on again.", "语音控制已关闭。请用 Ctrl+Alt+L 或“开始监听”重新打开。" },
            { "Waiting for an AI answer. Press F6 to check the answer.", "正在等待 AI 答案。按 F6 查看答案。" },
            { "Waiting for an answer", "正在等待答案" },
            { "Wake word off. Say ordinary reader commands such as next beat; no SpeakTab prefix required.", "唤醒词已关。直接说普通读谱命令，如 next beat；不需要加 SpeakTab 前缀。" },
            { "Wake word on. Start each Voice control command with SpeakTab, for example SpeakTab next beat.", "唤醒词已开。每个语音控制命令都以 SpeakTab 开头，例如 SpeakTab next beat。" },
            { "Windows has no English speech recognizer installed. Add English speech recognition in Windows language settings. Typed and keyboard controls still work.", "Windows 未安装英文语音识别器。请在 Windows 语言设置中添加英文语音识别。输入与键盘控制仍可用。" },
            { "Your connection returned no models. Press F4 to try again, or reconnect ChatGPT from the SpeakTab menu (F10). Your composition is kept.", "你的连接未返回模型。请按 F4 重试，或从 SpeakTab 菜单 (F10) 重新连接 ChatGPT。你的作曲已保留。" },
            { "Your system browser will ask you to authorize this app. Return here when it says to return to SpeakTab. This may take a few minutes.", "系统浏览器会请你授权此应用。当它提示返回 SpeakTab 时再回来。这可能需要几分钟。" },
            { " Enter your provider API key to continue.", " 请输入你的提供方 API 密钥以继续。" },
            { " F6 opens full recovery details.", " 按 F6 打开完整恢复详情。" },
            { " F7 reads conversation, F8 focuses your message.", " 按 F7 读对话，按 F8 聚焦你的消息。" },
            { " Original and current reading preserved.", " 原件与当前读谱已保留。" },
            { " Your selected file and request are kept. Nothing was sent for repair.", " 你选择的文件与请求已保留。没有发送任何修复内容。" },
            { "AI Repairs", "AI 修复" },
            { "AI returned text only. No verified chord, note, beat, or measure positions were recovered. Choose Open returned text in reader to read it with Ctrl+1, then compare the words with the original. The original file is unchanged.", "AI 只返回了文本。未恢复出任何已核实的和弦、音符、拍子或小节位置。请选择“在读谱器中打开返回的文本”，用 Ctrl+1 阅读，再对照原件比较文字。原文件未更改。" },
            { "All passages received. Joining the saved passages.", "全部段落已收到。正在合并已保存的段落。" },
            { "Cancel the current repair before opening ChatGPT website recovery.", "请先取消当前修复，再打开 ChatGPT 网站恢复。" },
            { "ChatGPT is not connected. Choose Connect or reconnect ChatGPT here, or use F4 on the main screen. You can also choose an API key mode here.", "ChatGPT 未连接。请在此选择“连接或重新连接 ChatGPT”，或在主界面按 F4。你也可以在此选择 API 密钥模式。" },
            { "ChatGPT sign-in could not finish: ", "ChatGPT 登录无法完成：" },
            { "ChatGPT sign-in stopped or timed out. Your selected file and request are kept. Choose Connect or reconnect ChatGPT to try again; nothing was sent for repair.", "ChatGPT 登录已停止或超时。你选择的文件与请求已保留。请选择“连接或重新连接 ChatGPT”重试；没有发送修复内容。" },
            { "Choose Continue unfinished repair before retrying flagged passages.", "请先选择“继续未完成的修复”，再重试标记的段落。" },
            { "Choose saved PDF repair progress", "选择已保存的 PDF 修复进度" },
            { "Complete ChatGPT sign-in in your browser, then return here.", "请先在浏览器中完成 ChatGPT 登录，然后回到这里。" },
            { "Continue unfinished repair", "继续未完成的修复" },
            { "Copy repair report", "复制修复报告" },
            { "Copy saved repair path", "复制已保存的修复路径" },
            { "Could not copy the repair report: ", "无法复制修复报告：" },
            { "Could not copy the saved repair path: ", "无法复制已保存的修复路径：" },
            { "Could not open the latest reading. ", "无法打开最新读谱。" },
            { "Elapsed time", "已用时间" },
            { "Elapsed time: ", "已用时间：" },
            { "Elapsed time: 00:00:00", "已用时间：00:00:00" },
            { "Enter your provider key, then load models or enter a file-capable model ID. Keys are used only for this session.", "请输入你的提供方密钥，然后加载模型或输入一个支持文件的模型 ID。密钥仅用于本次会话。" },
            { "File or request changed. Sending now starts a separate repair. Previous progress files are preserved; use Load saved PDF repair to continue the original request. For a correction to the received draft, use F8 and Ctrl+Shift+Enter instead of editing this initial request.", "文件或请求已更改。现在发送将开始一次单独的修复。之前的进度文件已保留；请使用“加载已保存的 PDF 修复”继续原请求。要修正收到的草稿，请用 F8 与 Ctrl+Shift+Enter，而不是编辑这份初始请求。" },
            { "Latest reading selected. F6 opens repair details.", "已选择最新读谱。按 F6 打开修复详情。" },
            { "Load saved PDF repair...", "加载已保存的 PDF 修复..." },
            { "No saved ChatGPT connection is available. Choose Connect or reconnect ChatGPT here, or use F4 on the main screen. You can also choose a provider API key here.", "没有可用的已保存 ChatGPT 连接。请在此选择“连接或重新连接 ChatGPT”，或在主界面按 F4。你也可以在此选择提供方 API 密钥。" },
            { "No unprocessed passages remain; review saved details.", "没有未处理的段落了；请检查已保存的详情。" },
            { "Partial repair details, F6", "部分修复详情，F6" },
            { "Provider API key:", "提供方 API 密钥：" },
            { "Reading the selected source for AI repair…", "正在读取所选来源以进行 AI 修复..." },
            { "Ready. Choose a file and model, then Send file to AI for repair. Files up to 20 MB; PDFs up to 20 pages.", "就绪。请选择文件与模型，然后“发送文件给 AI 修复”。文件上限 20 MB；PDF 上限 20 页。" },
            { "Rebuild saved reading", "重建已保存的读谱" },
            { "Rebuilding cancelled. Saved passages are kept.", "重建已取消。已保存的段落已保留。" },
            { "Repair flagged passages", "修复标记的段落" },
            { "Repair received. Checking whether its score can open in the reader…", "已收到修复。正在检查其乐谱能否在读谱器中打开..." },
            { "Repair status", "修复状态" },
            { "Repair stopped without an importable score. Original and current reading preserved. F6 opens the failure and recovery details.", "修复已停止，未得到可导入的乐谱。原件与当前读谱已保留。按 F6 打开失败与恢复详情。" },
            { "Repair stopped. ", "修复已停止。" },
            { "Retry repair", "重试修复" },
            { "Saved ChatGPT connection available. Load models, then send for repair.", "已保存的 ChatGPT 连接可用。请加载模型，然后发送修复。" },
            { "Saved PDF progress is available. Choose Continue unfinished repair to keep completed passages and send only the unprocessed range.", "有已保存的 PDF 进度。请选择“继续未完成的修复”，保留已完成的段落，只发送未处理的范围。" },
            { "Saved repair could not be loaded. ", "无法加载已保存的修复。" },
            { "Saved repair path copied.", "已复制已保存的修复路径。" },
            { "Session-only provider API key", "仅本次会话的提供方 API 密钥" },
            { "The new returned score is open. This conversation remains available for further questions or correction.", "新返回的乐谱已打开。本对话仍可用于进一步提问或修正。" },
            { "The recognized score could not be included. No correction request was sent; the saved score is preserved.", "无法包含识别出的乐谱。未发送修正请求；已保存的乐谱已保留。" },
            { "The targeted retry is finished. A readable score could not be recovered. F6 opens repair details.", "针对性重试已完成。未能恢复出可读乐谱。按 F6 打开修复详情。" },
            { "The targeted retry is finished. Some details remain uncertain. Alt+O opens the saved reading. F6 explains what remains.", "针对性重试已完成。部分详情仍不确定。按 Alt+O 打开已保存的读谱。按 F6 说明剩余内容。" },
            { "The targeted retry is finished. Some details remain uncertain. Alt+U uses the latest reading. F6 opens repair details.", "针对性重试已完成。部分详情仍不确定。按 Alt+U 使用最新读谱。按 F6 打开修复详情。" },
            { "What the AI should repair", "AI 应该修复什么" },
            { " as a website page in your browser. No tab or score was opened in SpeakTab. Use Alt+Tab to switch to the browser. ", " 作为浏览器中的网站页面。没有在 SpeakTab 中打开谱或乐谱。请用 Alt+Tab 切换到浏览器。" },
            { " passed the current usability filter and were added. ", " 条通过了当前可用性筛选并已添加。" },
            { " sourced pages; ", " 个来源页面；" },
            { "AI returned ", "AI 返回了 " },
            { "Account required", "需要账号" },
            { "Add a music page or file address", "添加音乐页面或文件地址" },
            { "Add a page or file address", "添加页面或文件地址" },
            { "Add to results", "加入结果" },
            { "Address added. Choose Download and open to check it.", "地址已添加。请选择“下载并打开”进行检查。" },
            { "All music includes tabs, chord charts and notation scores. Other choices narrow the material after the first search.", "全部音乐包括谱、和弦谱与记谱乐谱。其他选项在首次搜索后缩小材料范围。" },
            { "Another result is selected. Check its details, then choose Download and open.", "已选择另一条结果。请检查其详情，然后选择“下载并打开”。" },
            { "Checking actual files and chart text. Unusable, paid and blocked results are hidden by default.", "正在检查实际文件与谱文本。默认隐藏不可用、付费与屏蔽的结果。" },
            { "Checking the selected page or file. ", "正在检查所选页面或文件。" },
            { "Checking the supplied address for usable music.", "正在检查提供的地址是否有可用音乐。" },
            { "Choose a source with a sign-in page first.", "请先选择一个带登录页面的来源。" },
            { "Choose a website in Source filter, then choose Browse selected website.", "请先在“来源筛选”中选择一个网站，然后选择“浏览所选网站”。" },
            { "Could not open Songs folder: ", "无法打开 Songs 文件夹：" },
            { "Could not open browser: ", "无法打开浏览器：" },
            { "Could not save this selection. ", "无法保存此选择。" },
            { "Download and open", "下载并打开(&D)" },
            { "Download cancelled or timed out. No completed music file was saved. You can select another result.", "下载已取消或超时。没有保存完整的音乐文件。你可以选择另一条结果。" },
            { "Download cancelled. No file was saved.", "下载已取消。没有保存文件。" },
            { "Each row names its material and access. Enter downloads and opens checked music in SpeakTab. A row marked Website page opens only in your browser and saves no score.", "每行标明其材料与访问方式。按 Enter 下载并在 SpeakTab 中打开已检查的音乐。标记为“网站页面”的行只在浏览器中打开，不保存乐谱。" },
            { "Enter a public HTTPS music-page or file address.", "请输入公开的 HTTPS 音乐页面或文件地址。" },
            { "Enter an artist or song first.", "请先输入艺术家或歌曲。" },
            { "Enter an artist or song, or select a page first.", "请先输入艺术家或歌曲，或选择一个页面。" },
            { "Find music", "查找音乐" },
            { "Find song tabs and chord charts", "查找歌曲谱与和弦谱" },
            { "Guided search and import", "引导式搜索与导入" },
            { "Have a music file already? Close search with Escape. In the Reader press Ctrl+O and open it from wherever you saved it.\r\n\r\n", "已经有音乐文件了？按 Esc 关闭搜索。在读谱器中按 Ctrl+O，从你保存它的位置打开。\r\n\r\n" },
            { "If the browser shows selectable tab or chord text, copy it and use Paste page text (Ctrl+Shift+V). Complete any purchase or sign-in on the source site. Check that it provides a PDF, Guitar Pro, or MusicXML file. Back in this window, Tab to Open downloaded file and press Space to choose the file. To use File, Open (Ctrl+O) in the Reader, close search with Escape.", "如果浏览器显示可选择的谱或和弦文本，请复制它并使用“粘贴页面文本 (Ctrl+Shift+V)”。请在来源网站完成任何购买或登录。确认它提供 PDF、Guitar Pro 或 MusicXML 文件。回到本窗口，Tab 到“打开已下载的文件”并按空格选择文件。要在读谱器中使用“文件、打开 (Ctrl+O)”，请按 Esc 关闭搜索。" },
            { "Last download failed: ", "上次下载失败：" },
            { "Material to find", "要找的材料" },
            { "Music page or file HTTPS address", "音乐页面或文件 HTTPS 地址" },
            { "Music results with material type and file or page access", "音乐结果，含材料类型与文件或页面访问方式" },
            { "Music search status", "音乐搜索状态" },
            { "Only checked importable music", "仅显示已检查的可导入音乐" },
            { "Open source in browser (D)", "在浏览器中打开来源(&D)" },
            { "Opened ", "已打开 " },
            { "Paid", "付费" },
            { "Paste the HTTPS address you found. It will become a selectable row; Download and open checks it for a file or chart text.", "请粘贴你找到的 HTTPS 地址。它会成为可选的一行；“下载并打开”会检查它是否有文件或谱文本。" },
            { "Retry this download", "重试此次下载(&D)" },
            { "Return to search", "返回搜索" },
            { "Saved ", "已保存 " },
            { "Search and import steps", "搜索与导入步骤" },
            { "Select a result or example page first.", "请先选择一条结果或示例页面。" },
            { "Selected page details", "所选页面详情" },
            { "Song results with material type and file or page access", "歌曲结果，含材料类型与文件或页面访问方式" },
            { "Songs folder: ", "Songs 文件夹：" },
            { "Source filter", "来源筛选" },
            { "Tab search status", "谱搜索状态" },
            { "That page is marked as an excerpt or preview. Nothing was downloaded. Open its source in your browser if you want to inspect it.", "该页面被标记为摘录或预览。没有下载任何内容。如果你想查看它，请在浏览器中打开其来源。" },
            { "The linked file could not be read. The source page has chart text you can save instead.", "无法读取链接的文件。来源页面有可以保存的谱文本。" },
            { "This address did not provide importable music. Open its source page and use Paste page text (Ctrl+Shift+V) if it has selectable notation.", "此地址未提供可导入的音乐。请打开其来源页面，如果它有可选择的记谱，请使用“粘贴页面文本 (Ctrl+Shift+V)”。" },
            { "This source is marked as an excerpt or preview. Nothing was saved. Search for a complete score or open a local structured score instead.", "此来源被标记为摘录或预览。没有保存任何内容。请搜索完整乐谱，或打开本地结构化乐谱。" },
            { "View access or purchase page (D)", "查看访问或购买页面(&D)" },
            { "excerpt or preview", "摘录或预览" },
            { " Try its MuseScore page or original edition.", " 请试试它的 MuseScore 页面或原版。" },
            { " Use Browse selected source or try again.", " 请使用“浏览所选来源”或重试。" },
            { "Cancel lookup or download", "取消查找或下载" },
            { "Catalogue lookup could not finish: ", "目录查找无法完成：" },
            { "Could not open the website: ", "无法打开网站：" },
            { "Download and open chosen score file", "下载并打开所选乐谱文件" },
            { "Download cancelled. Nothing opened.", "下载已取消。没有打开任何内容。" },
            { "Downloading ", "正在下载 " },
            { "Enter the composer or title you know, then choose Search collection. Instrument keywords are not used for these collections.", "请输入你知道的作曲家或标题，然后选择“搜索合集”。乐器关键词不用于这些合集。" },
            { "File to download", "要下载的文件" },
            { "File to download:", "要下载的文件：" },
            { "Find notation", "查找记谱" },
            { "Find written scores by composer or title. Source chooses a collection or website; instrument keywords can narrow website results but do not verify the parts in a score. OpenScore lists downloadable MusicXML, MuseScore and PDF files here. Website searches open in your browser. Check the parts after opening a file in SpeakTab.", "按作曲家或标题查找书面乐谱。来源选择合集或网站；乐器关键词可以缩小网站结果，但不能验证乐谱中的声部。OpenScore 在此列出可下载的 MusicXML、MuseScore 与 PDF 文件。网站搜索在浏览器中打开。请在 SpeakTab 中打开文件后检查声部。" },
            { "Lookup cancelled. No score downloaded.", "查找已取消。没有下载乐谱。" },
            { "Lookup stopped. Completed results remain available.", "查找已停止。已完成的结果仍可用。" },
            { "MuseScore page", "MuseScore 页面" },
            { "No public source page was supplied.", "未提供公开来源页面。" },
            { "Open example library", "打开示例库" },
            { "OpenScore pieces", "OpenScore 曲目" },
            { "OpenScore results — arrows choose a piece; Enter downloads the chosen file:", "OpenScore 结果——方向键选择曲目；按 Enter 下载所选文件：" },
            { "Opened a source website page in your browser. No score was opened or saved in SpeakTab. Choose a permitted MusicXML, MuseScore or PDF download there, return here, then Open downloaded file.", "已在浏览器中打开一个来源网站页面。没有在 SpeakTab 中打开或保存乐谱。请在那里选择一个允许的 MusicXML、MuseScore 或 PDF 下载，回到这里，再“打开已下载的文件”。" },
            { "Original PDF edition on IMSLP", "IMSLP 上的原版 PDF" },
            { "Reading the OpenScore catalogue.", "正在读取 OpenScore 目录。" },
            { "Score lookup status", "乐谱查找状态" },
            { "Score result details and download guidance", "乐谱结果详情与下载指南" },
            { "Search an OpenScore collection, choose a piece and a file first.", "请先搜索一个 OpenScore 合集，选择曲目与文件。" },
            { "Search collection", "搜索合集" },
            { "Search on website", "在网站上搜索" },
            { "Search opens your composer, title and instrument query on the selected website. Nothing is downloaded automatically.", "搜索会在所选网站上打开你的作曲家、标题与乐器查询。不会自动下载任何内容。" },
            { "Search selected score source", "搜索所选乐谱来源" },
            { "The Samples folder is missing. Extract the complete Windows package or get Samples.zip from the latest GitHub release. The repository also has a Samples folder.", "Samples 文件夹缺失。请解压完整的 Windows 安装包，或从最新 GitHub 发布中获取 Samples.zip。仓库里也有一个 Samples 文件夹。" },
            { "The file could not be downloaded: ", "无法下载该文件：" },
            { "This opens the fixed MusicXML example library. Composer, title and instrument filters are not used; many scores are excerpts.", "这将打开固定的 MusicXML 示例库。作曲家、标题与乐器筛选不适用；许多乐谱是摘录。" },
            { "Try a free original sample score", "试用免费原版示例乐谱" },
            { "No matching catalogue entries. Try fewer title words or another composer. This collection is not a complete classical library.", "没有匹配的目录条目。请少用几个标题词或换一位作曲家。这个合集不是完整的古典曲库。" },
            { " Narrow the search to show other matches.", " 请缩小搜索以显示其他匹配。" },
            { "\r\nBeat positions count quarter notes from the start of the printed measure. Repeats are not unfolded.\r\nSource: ", "\r\n拍位置从印刷小节开始按四分音符计数。不展开反复。\r\n来源：" },
            { " Your original is unchanged. You do not need to save here. Recommended next step: Fix reading with AI in SpeakTab. The connected assistant can inspect the original visually; the original is already selected. Nothing is sent until you choose Send file to AI for repair. Use ChatGPT website instead prepares a request for your separate browser session.", " 你的原件未更改。你不需要在此保存。建议的下一步：用 SpeakTab 中的 AI 修复读谱。已连接的助手可以直观检查原件；原件已选定。在你选择“发送文件给 AI 修复”之前不会发送任何东西。“改用 ChatGPT 网站”会为你的单独浏览器会话准备一个请求。" },
            { " separate score files. No reading was selected. The files remain in ", " 个单独的乐谱文件。没有选择读谱。文件保留在 " },
            { ", measure ", "，小节 " },
            { ", staff ", "，谱表 " },
            { ". Fix reading with AI in SpeakTab can inspect the full original PDF without choosing one movement.", "。用 SpeakTab 中的 AI 修复读谱可以检查完整原 PDF，无需选择一个乐章。" },
            { ". This does not confirm that recognition is correct. The original and recognized music are kept separately. You can continue reviewing another part or staff.", "。这不能证明识别正确。原件与识别出的音乐分开保留。你可以继续检查另一个声部或谱表。" },
            { ". This is the full recognized score, not just the selected staff. Review warnings remain inside it. Recognition accuracy and original-page coverage still need checking.", "。这是完整的识别乐谱，不只是所选谱表。检查警告保留在其中。识别准确性与原页覆盖仍需检查。" },
            { "Cancel recognition", "取消识别" },
            { "Cancel recognition before opening ChatGPT website recovery.", "请先取消识别，再打开 ChatGPT 网站恢复。" },
            { "Cancel recognition first, then choose Fix reading with AI in SpeakTab.", "请先取消识别，然后选择“在 SpeakTab 中用 AI 修复读谱”。" },
            { "Checking selectable chords, lyrics and tablature before staff recognition.", "正在检查可选择的和弦、歌词与谱表，然后再进行谱表识别。" },
            { "Checking the selected source before local recognition.", "正在检查所选来源，然后再进行本地识别。" },
            { "Choose PDF, image or MusicXML", "选择 PDF、图片或 MusicXML" },
            { "Choose PDF, image or MusicXML to begin.", "请选择 PDF、图片或 MusicXML 开始。" },
            { "Choose a PDF, image or MusicXML file. Check the recovered notes before reading or playing them. For missing or incorrect music, choose Fix reading with AI in SpeakTab or Use ChatGPT website instead.", "请选择一个 PDF、图片或 MusicXML 文件。请在读或播放恢复的音符前检查它们。对于缺失或错误的音乐，请选择“在 SpeakTab 中用 AI 修复读谱”或“改用 ChatGPT 网站”。" },
            { "Choose printed sheet music", "选择印刷乐谱" },
            { "Choose recognized score", "选择识别出的乐谱" },
            { "Could not open recognized score: ", "无法打开识别出的乐谱：" },
            { "Could not save recognized score: ", "无法保存识别出的乐谱：" },
            { "Export selected staff as text", "将所选谱表导出为文本" },
            { "Fix reading with AI in SpeakTab", "在 SpeakTab 中用 AI 修复读谱" },
            { "Import PDF or scanned music", "导入 PDF 或扫描音乐" },
            { "Local recognition activity", "本地识别活动" },
            { "Local recognition could not open a reading: ", "本地识别无法打开读谱：" },
            { "Local recognition elapsed time", "本地识别已用时间" },
            { "Local recognition finished and saved ", "本地识别已完成并保存了 " },
            { "Local recognition finished. Recovered music needs review.", "本地识别已完成。恢复的音乐需要检查。" },
            { "Local recognition is idle.", "本地识别空闲。" },
            { "Local recognition progress", "本地识别进度" },
            { "No reading was opened. ", "没有打开读谱。" },
            { "Open the original file first so it can be selected for repair.", "请先打开原文件，以便选择它进行修复。" },
            { "Read and play recovered music", "读取并播放恢复的音乐" },
            { "Read selected score", "读取所选乐谱" },
            { "Recognition is no longer running. Read the status for the result or stop reason.", "识别已不再运行。请阅读状态了解结果或停止原因。" },
            { "Recognition stopped before a reading was opened. You do not need to save anything in this window. Your original is unchanged. Next: choose Fix reading with AI in SpeakTab to have the connected assistant inspect the original. You can also try local recognition again with a clearer scan. Partial files, if any, are not confirmed readings.", "识别在打开读谱前已停止。你不需要在本窗口保存任何东西。你的原件未更改。下一步：选择“在 SpeakTab 中用 AI 修复读谱”，让已连接的助手检查原件。你也可以用更清晰的扫描再次尝试本地识别。部分文件（如果有）不是确认的读谱。" },
            { "Recognize or open a score first. No score is ready to save.", "请先识别或打开乐谱。没有可保存的乐谱。" },
            { "Recognizing printed music locally. This may take several minutes. Cancel recognition is available.", "正在本地识别印刷音乐。这可能需要几分钟。“取消识别”可用。" },
            { "Return to SpeakTab", "返回 SpeakTab" },
            { "Save music as MusicXML (Ctrl+S)", "将音乐保存为 MusicXML (Ctrl+S)" },
            { "Saved all recognized parts and measures to ", "全部识别出的声部与小节已保存到 " },
            { "Selected written note details", "所选书面音符详情" },
            { "Sheet music recognition status", "乐谱识别状态" },
            { "Text copy saved for the selected part and staff: ", "已为所选声部与谱表保存文本副本：" },
            { "Use ChatGPT website instead", "改用 ChatGPT 网站" },
            { "Written notes and rests in selected measure", "所选小节中的书面音符与休止符" },
            { "Add guitar harmonic", "添加吉他泛音" },
            { "Answer ChatGPT (F5)", "回答 ChatGPT (F5)" },
            { "Apply reviewed changes (Ctrl+Shift+Enter)", "应用已检查的更改 (Ctrl+Shift+Enter)" },
            { "Authored music in measure order", "按小节顺序创作的音乐" },
            { "Braille music", "盲文音乐" },
            { "ChatGPT model for score interpretation", "用于乐谱解读的 ChatGPT 模型" },
            { "Choose model (Ctrl+Alt+M)", "选择模型 (Ctrl+Alt+M)" },
            { "Choose notes and rhythm (Ctrl+E)", "选择音符与节奏 (Ctrl+E)" },
            { "Complete ChatGPT sign-in in your browser, then return here. Your composition is kept.", "请先在浏览器中完成 ChatGPT 登录，然后回到这里。你的作曲已保留。" },
            { "Composer preview — ", "作曲预览——" },
            { "Composer status", "作曲器状态" },
            { "Connect or load ChatGPT models (F4)", "连接或加载 ChatGPT 模型 (F4)" },
            { "Create a new score", "创建新乐谱" },
            { "Create score", "创建乐谱" },
            { "Describe music to add or change", "描述要添加或更改的音乐" },
            { "Discard proposal", "放弃建议" },
            { "Exact proposed score changes", "确切的建议乐谱更改" },
            { "First playback measure", "首个播放小节" },
            { "Hear proposed score", "试听建议的乐谱" },
            { "Interpret with ChatGPT", "用 ChatGPT 解读" },
            { "Keyboard help", "键盘帮助" },
            { "Last playback measure", "末个播放小节" },
            { "Listening. Check pitches, octaves and durations in the transcript.", "正在聆听。请检查逐字稿中的音高、八度与时值。" },
            { "Load available models", "加载可用模型" },
            { "New piano score: 4/4, no sharps or flats, 88 quarter notes per minute, four measures. Use New score to choose an instrument, one singer or an ensemble. How to compose explains the controls; Source guide in score lookup compares reader and composer instrument support.", "新钢琴乐谱：4/4，无升降号，每分钟 88 个四分音符，共四小节。请用“新建乐谱”选择乐器、独唱或合奏。“如何作曲”会解释控件；乐谱查找中的“来源指南”比较读谱器与作曲器的乐器支持。" },
            { "New score — SpeakTab composer", "新乐谱——SpeakTab 作曲器" },
            { "No new notes entered. Ctrl+E opens note entry.", "未输入新音符。按 Ctrl+E 打开音符输入。" },
            { "Notes already added, normal text view, Ctrl+Alt+R", "已添加的音符，普通文本视图，Ctrl+Alt+R" },
            { "Parts", "声部" },
            { "Play measures", "播放小节" },
            { "Play score (Ctrl+P)", "播放乐谱 (Ctrl+P)" },
            { "Playback part", "播放声部" },
            { "Practice - ", "练习——" },
            { "Preview direct entry (Ctrl+Enter)", "预览直接输入 (Ctrl+Enter)" },
            { "Read ChatGPT reply (F6)", "朗读 ChatGPT 回复 (F6)" },
            { "Read score in SpeakTab", "在 SpeakTab 中读谱" },
            { "Restored changes waiting for review.", "已恢复等待检查的更改。" },
            { "Returned from the Reader preview. Your composing project remains open.", "已从读谱器预览返回。你的作曲工程仍打开着。" },
            { "Rhythm line", "节奏线" },
            { "Rhythm line — normally 1", "节奏线——通常为 1" },
            { "SpeakTab score composer", "SpeakTab 乐谱作曲器" },
            { "Staff", "谱表" },
            { "Start or stop local dictation", "开始或停止本地听写" },
            { "The main menu is available when this composer is opened from SpeakTab.", "从 SpeakTab 打开此作曲器时，主菜单可用。" },
            { "The score changed after preview. Create a fresh preview.", "乐谱在预览后已更改。请创建新的预览。" },
            { "Title", "标题" },
            { "Type any words you remember. Press Down Arrow or Tab to reach the results. Use Up or Down to choose and Enter to open. Escape closes the list.", "输入你记得的任何词语。按向下方向键或 Tab 到达结果。用上/下选择，按 Enter 打开。按 Esc 关闭列表。" },
            { "Unfinished note entry kept. Ctrl+E resumes it. Ctrl+S saves it with the project.", "未完成的音符输入已保留。按 Ctrl+E 继续。按 Ctrl+S 随工程保存。" },
            { "Written music text", "书面音乐文本" },
            { "You can describe the same music in several ways. Tab to How to compose and press Space for the supported forms. Ctrl+Enter previews locally. Interpret with ChatGPT handles freer requests.", "你可以用几种方式描述同一音乐。Tab 到“如何作曲”并按空格查看支持的形式。Ctrl+Enter 在本地预览。用 ChatGPT 解读可处理更自由的请求。" },
            { "through", "到" },
            { "AI teacher API access key (Ctrl+Shift+K):", "AI 教师 API 访问密钥 (Ctrl+Shift+K)：" },
            { "AI teacher always uses spoken replies. Speak ChatGPT answers changes only the separate ChatGPT conversation.", "AI 教师始终使用语音回复。“朗读 ChatGPT 答案”只改变单独的 ChatGPT 对话。" },
            { "AI voice", "AI 语音" },
            { "Allow labelled chord suggestions", "允许标注的和弦建议" },
            { "Alternate references are available on the main lesson screen.", "主课程屏幕上有备用参考资料。" },
            { "Answer and voice model routing", "答案与语音模型路由" },
            { "ChatGPT conversation", "ChatGPT 对话" },
            { "Control Alt S toggles this saved choice. Unchecked uses the screen reader.", "Ctrl+Alt+S 切换此已保存的选择。取消勾选则使用读屏软件。" },
            { "Control Alt W changes the optional ChatGPT speech output.", "Ctrl+Alt+W 更改可选的 ChatGPT 语音输出。" },
            { "Conversation / send (F8)", "对话/发送 (F8)" },
            { "Enter your OpenAI API key in AI teacher API access key to record or speak. Typed questions still work. Claude's key and ChatGPT sign-in cannot be used as the voice key.", "请在“AI 教师 API 访问密钥”中输入你的 OpenAI API 密钥以录音或说话。输入的问题仍可用。Claude 的密钥与 ChatGPT 登录不能用作语音密钥。" },
            { "F5 focuses this question. Enter sends.", "按 F5 聚焦此问题。按 Enter 发送。" },
            { "F6 focuses this answer.", "按 F6 聚焦此答案。" },
            { "F8 follows the selected mode: Windows voice for regular answers, or Live AI teacher with AI voice for a live lesson. The separate Voice control uses Ctrl+Alt+L for fixed commands. Ask to find a song by title and artist; the teacher can speak checked search options. Ultimate Guitar membership searches open in your browser. F9 turns off the microphone and ends the lesson. Windows voice remains available.", "按 F8 按所选模式执行：常规答案用 Windows 语音，实时 AI 教师用 AI 语音进行实时课程。单独的语音控制用 Ctrl+Alt+L 执行固定命令。按标题与艺术家向 Ask 查找歌曲；教师可以说出已检查的搜索选项。Ultimate Guitar 会员搜索在浏览器中打开。按 F9 关闭麦克风并结束课程。Windows 语音仍可用。" },
            { "Lesson microphone:", "课程麦克风：" },
            { "Live AI teacher", "实时 AI 教师" },
            { "Ready.", "就绪。" },
            { "Remember AI teacher API access key securely on this Windows account", "在此 Windows 账号上安全记住 AI 教师 API 访问密钥" },
            { "Replay answer (F7)", "重播答案 (F7)" },
            { "Restart ChatGPT question dictation after replies", "在回复后重新开始 ChatGPT 问题听写" },
            { "Restart ChatGPT question dictation after replies: ", "在回复后重新开始 ChatGPT 问题听写：" },
            { "Send question (F8)", "发送问题 (F8)" },
            { "Send spoken question now", "立即发送语音问题" },
            { "Speak answers", "朗读答案" },
            { "Speak answers (off: screen reader only)", "朗读答案（关：仅读屏软件）" },
            { "Speech speed, Control Alt Up faster, Control Alt Down slower", "语速，Ctrl+Alt+上加快，Ctrl+Alt+下减慢" },
            { "Speed:", "语速：" },
            { "Status", "状态" },
            { "Stop (F9)", "停止 (F9)" },
            { "Teacher microphone", "教师麦克风" },
            { "Teacher speaking", "教师正在说话" },
            { "Test selected voice, Control Alt T", "测试所选语音，Ctrl+Alt+T" },
            { "Test voice (Ctrl+Alt+T)", "测试语音 (Ctrl+Alt+T)" },
            { "This preference belongs to ChatGPT question dictation. AI teacher listens after F8 until F9. Voice control uses Ctrl+Alt+L separately.", "此偏好属于 ChatGPT 问题听写。AI 教师在按 F8 后一直聆听，直到按 F9。语音控制单独使用 Ctrl+Alt+L。" },
            { "1 — normal entry", "1——常规输入" },
            { "Add a guitar or ukulele part first.", "请先添加一个吉他或尤克里里声部。" },
            { "Add a musical part.", "添加一个乐谱声部。" },
            { "Add chosen guitar string and fret to notes sounding together", "将所选吉他弦与品加入同时发声的音符" },
            { "Add chosen string and fret", "添加所选弦与品" },
            { "Add notes or a rest", "添加音符或休止符" },
            { "Add this pitch to chord", "将此音高加入和弦" },
            { "All parts", "全部声部" },
            { "Apply music operation to", "将音乐操作应用于" },
            { "Beat", "拍" },
            { "C4 is sounding middle C. Guitar and bass staff notation is written one octave higher; ukulele is written at its sounding octave. Guitar uses six strings; bass and ukulele use four. Bass string 1 is G2, 2 D2, 3 A1 and 4 E1. Bass here means the four-string instrument; a bass singer uses Voice. Ukulele string 1 is A4, 2 E4, 3 C4, and 4 G4 for high G or G3 for low G. High G is re-entrant: string numbers do not mean low-to-high pitch. Changing Instrument resets its tuning defaults; review them before applying. Fret numbers count from the capo. Piano and harp have two staves. Harp pedal diagrams do not retune notes.", "C4 是实际中央 C。吉他与贝斯谱表记谱比实际高一个八度；尤克里里按实际八度记谱。吉他用六根弦；贝斯与尤克里里用四根弦。贝斯 1 弦是 G2，2 弦 D2，3 弦 A1，4 弦 E1。此处的贝斯指四弦乐器；贝斯歌手请用 Voice。尤克里里 1 弦是 A4，2 弦 E4，3 弦 C4，4 弦 G4（高 G）或 G3（低 G）。高 G 是复位调弦：弦号不代表从低到高的音高。更改乐器会重置其调弦默认值；请在应用前检查。品数从变调夹开始计数。钢琴与竖琴有两个谱表。竖琴踏板图不改变音符音高。" },
            { "Change the selected note, chord or rest. To change a pitch, replace its existing line in Notes in selected note or chord. Add this pitch to chord adds another simultaneous tone. Preview change shows the old and new music; Apply replaces the selected item.", "更改所选音符、和弦或休止符。要更改音高，请在“所选音符或和弦中的音符”里替换其现有行。“将此音高加入和弦”会添加另一个同时发声的音。“预览更改”显示新旧音乐；“应用”替换所选项。" },
            { "Check this entry", "检查此条目" },
            { "Choose a guitar string and fret", "选择吉他弦与品" },
            { "Choose a pitch", "选择音高" },
            { "Chord symbol — optional: C, Am, or Nashville 1 or 6m", "和弦符号——可选：C、Am，或纳什维尔 1 或 6m" },
            { "Chosen guitar fret", "所选吉他品" },
            { "Chosen guitar string", "所选吉他弦" },
            { "Connection from preceding guitar note", "与前一吉他音符的连接" },
            { "Copy destination or insertion count", "复制目标或插入数量" },
            { "Copy measures", "复制小节" },
            { "Delete measures", "删除小节" },
            { "Direction at first measure", "首小节的方向" },
            { "Duration", "时值" },
            { "Dynamic", "力度" },
            { "Edit musical event", "编辑音乐事件" },
            { "Editing notes and chords", "编辑音符与和弦" },
            { "End repeat", "结束反复" },
            { "Expression behavior", "表情行为" },
            { "First measure", "首小节" },
            { "For unpitched percussion, this box contains one sound name per line, such as Bass Drum 1 or Acoustic Snare. All listed sounds start together. Use the Percussion sound selector and Add this percussion sound, or replace the names in the box. Choose duration, position and any rest separately. Pitched note names do not belong on this part.", "对于无音高打击乐，此框每行包含一个音色名，如 Bass Drum 1 或 Acoustic Snare。所列声音同时开始。请使用“打击乐音色”选择器与“添加此打击乐音色”，或替换框中的名称。请分别选择时值、位置与休止符。带音高的音符名不属于此声部。" },
            { "Fret", "品" },
            { "Guitar or ukulele part", "吉他或尤克里里声部" },
            { "Guitar or ukulele strum or picking pattern", "吉他或尤克里里扫弦或拨弦模式" },
            { "Guitar palm mute", "吉他手掌闷音" },
            { "Insert measures", "插入小节" },
            { "Keep preceding signature", "保留之前的调号" },
            { "Last measure", "末小节" },
            { "Length of each pattern step", "每个模式步骤的长度" },
            { "Lyric alignment", "歌词对齐" },
            { "Lyrics at the selected note", "所选音符处的歌词" },
            { "Measure", "小节" },
            { "Measure tools", "小节工具" },
            { "New key signature", "新调号" },
            { "New meter denominator; 0 inherits", "新拍号分母；0 表示继承" },
            { "New meter numerator; 0 inherits", "新拍号分子；0 表示继承" },
            { "New tempo; 0 inherits", "新速度；0 表示继承" },
            { "Note", "音符" },
            { "Note entry examples", "音符输入示例" },
            { "Notes in selected note or chord", "所选音符或和弦中的音符" },
            { "Octave", "八度" },
            { "One pitch per line, e.g. C4, E4, G4. Guitar, bass or ukulele: supply the actual string and fret, such as string 1 fret 0. Add tie to continue the same note into the next event. All lines here sound together.", "每行一个音高，如 C4、E4、G4。吉他、贝斯或尤克里里：请提供实际弦与品，如 1 弦 0 品。添加延音线可将同一音符延续到下一事件。此处所有行同时发声。" },
            { "Operation", "操作" },
            { "Palm mute the pattern", "闷音弹奏该模式" },
            { "Part", "声部" },
            { "Pattern for one complete measure", "一个完整小节的模式" },
            { "Pattern instructions", "模式说明" },
            { "Pattern type", "模式类型" },
            { "Picking", "拨弦" },
            { "Pitch accidental", "音高变音记号" },
            { "Pitch and tuning convention", "音高与调弦约定" },
            { "Pitch letter", "音高字母" },
            { "Pitch octave", "音高八度" },
            { "Played strings and frets, one per line", "演奏的弦与品，每行一个" },
            { "Preview change", "预览更改" },
            { "Select a note for the lyric.", "请为歌词选择一个音符。" },
            { "Set measure directions or signature", "设置小节方向或记号" },
            { "Slurs connect actual note onsets in one voice; they do not join notes as ties. Pedal sustains both piano staves. Crescendos change the strength of successive attacks. End beat may be one past the measure's beat count for a bar-end release.", "连音线连接同一声部中实际音符的起音；它们不像延音线那样连接音符。踏板延音同时作用于两个钢琴谱表。渐强改变连续起音的力度。结束拍可以比小节拍数多一拍，用于小节末的释放。" },
            { "Start repeat", "开始反复" },
            { "String", "弦" },
            { "Strum", "扫弦" },
            { "Supply a voicing, for example string 6 fret 0 on one line and string 1 fret 0 on another. D and U are down/up strums; - is a rest. Picking uses string numbers: 6 3 2 1 6 3 2 1. Join simultaneous plucks with +. For ukulele use only strings 1 through 4; an optional eighth-note picking pattern is 4 3 2 1 4 3 2 1. The pattern must fill each selected measure exactly. It adds notes; occupied time is rejected.", "请提供一个和弦指法，例如一行写 6 弦 0 品，另一行写 1 弦 0 品。D 与 U 是下/上扫弦；- 是休止符。拨弦使用弦号：6 3 2 1 6 3 2 1。同时拨弦用 + 连接。尤克里里只用 1 至 4 弦；可选的八分音符拨弦模式是 4 3 2 1 4 3 2 1。模式必须恰好填满每个所选小节。它会添加音符；已占用的时间会被拒绝。" },
            { "Syllable within word", "词内音节" },
            { "This is a rest", "这是休止符" },
            { "Total plays at repeat end", "反复结束时的总演奏次数" },
            { "Transpose passage", "移调段落" },
            { "Transpose semitones", "移调半音数" },
            { "Tuplet actual notes", "连音实际音符数" },
            { "Tuplet normal notes", "连音常规音符数" },
            { "Type the word or syllable sung on this selected note. single means a complete word; begin is its first syllable; middle is an interior syllable; end is its last syllable. Example: Hel with begin on one note, lo with end on the next. The example is optional. Verse selects a separate line of lyrics: leave 1 for ordinary entry. Word continues over later notes writes an extender for one syllable held across notes; do not repeat the word on those notes. Empty text removes only this verse here. Preview change, then Apply reviewed changes saves the edit to the working score; Ctrl+S saves the project. Playback uses a wordless voice.", "请输入在此所选音符上唱的词或音节。single 表示完整词；begin 是其首音节；middle 是中间音节；end 是末音节。例如：Hel 用 begin 在一个音符上，lo 用 end 在下一个音符上。该示例可选。Verse 选择另一行歌词：常规输入请留 1。“词延续到后续音符”会为一个跨音符保持的音节写延长线；请勿在那些音符上重复该词。空文本仅删除此处的该 verse。预览更改，然后“应用已检查的更改”将编辑保存到工作乐谱；Ctrl+S 保存工程。播放使用无词人声。" },
            { "Update the lyric at this exact note.", "更新此确切音符处的歌词。" },
            { "Update this part; existing pitches and fingerings will be checked against its explicit tuning.", "更新此声部；现有音高与指法将对照其明确调弦进行检查。" },
            { "Use a tuplet, such as a triplet", "使用连音，如三连音" },
            { "Verse", "段" },
            { "Word continues over later notes", "词延续到后续音符" },
            { "Word or syllable", "词或音节" },
            { "Written direction or note", "书面指示或注释" },
            { " - New tab", "——新谱" },
            { " Nothing was sent; saved files are preserved.", " 没有发送任何内容；已保存的文件已保留。" },
            { " Press Ctrl+R for explanations and choices.", " 按 Ctrl+R 查看说明与选项。" },
            { " is ready. ", " 已就绪。" },
            { " measures. Use Left and Right Arrow to continue through all measures. Beat labels are estimated from text spacing, not written timing.", " 小节。请用左/右方向键继续遍历所有小节。拍标签是根据文本间距估算的，不是书面时值。" },
            { " pages. Review the source summary with Ctrl+1. Ctrl+Shift+B reports missing music.", " 页。请用 Ctrl+1 检查来源摘要。Ctrl+Shift+B 报告缺失音乐。" },
            { " percent. ", " %。" },
            { " tab note groups in ", " 个谱音符组，位于 " },
            { ". Ctrl+S saves this choice with the reading.", "。按 Ctrl+S 将此选择随读谱保存。" },
            { ". Please wait.", "。请稍候。" },
            { "Beats (Ctrl+2):", "拍 (Ctrl+2)：" },
            { "Beginning of score.", "乐谱开头。" },
            { "Braille music course...", "盲文音乐课程..." },
            { "Close help", "关闭帮助" },
            { "Controls", "控件" },
            { "Could not list musical parts. ", "无法列出乐谱声部。" },
            { "Could not open ", "无法打开 " },
            { "Could not open the Repaired Music folder.", "无法打开 Repaired Music 文件夹。" },
            { "Could not play: ", "无法播放：" },
            { "SpeakTab playback error", "SpeakTab 播放错误" },
            { "Nylon acoustic guitar", "尼龙弦原声吉他" },
            { "Unsupported music file extension.", "不支持的音乐文件扩展名。" },
            { "Invalid nylon guitar recording bank.", "尼龙弦吉他录音库无效。" },
            { "Invalid nylon guitar sample.", "尼龙弦吉他采样无效。" },
            { "The nylon guitar recordings are missing.", "缺少尼龙弦吉他录音。" },
            { "Unexpected nylon guitar sample data.", "尼龙弦吉他采样数据异常。" },
            { "Current explanation copied.", "当前说明已复制。" },
            { "Custom open string notes, high to low", "自定义空弦音，从高到低" },
            { "Describe current music", "描述当前音乐" },
            { "Description text file created automatically: ", "描述文本文件已自动创建：" },
            { "End of score.", "乐谱结尾。" },
            { "File loaded. Chord bars become a beat guide; six-string fret tab beat labels are estimated from spacing.", "文件已加载。和弦小节成为拍指南；六弦品谱的拍标签是根据间距估算的。" },
            { "Find a marking", "查找标记" },
            { "First measure.", "首小节。" },
            { "Follow playback off.", "跟随播放已关。" },
            { "Follow playback on.", "跟随播放已开。" },
            { "Full description of current beat", "当前拍的完整描述" },
            { "Full details of the selected beat. F1 explains the reading styles.", "所选拍的完整详情。按 F1 了解读谱方式。" },
            { "Go", "前往" },
            { "Go to measure", "转到小节" },
            { "Harmonica tab could not be played. ", "口琴谱无法播放。" },
            { "Import canceled because the source text changed while the file was loading.", "导入已取消，因为文件加载时来源文本发生了变化。" },
            { "Imported tab or chord chart text", "已导入的谱或和弦谱文本" },
            { "Last measure.", "末小节。" },
            { "Loading ", "正在加载 " },
            { "Marking and direction", "标记与方向" },
            { "Measure number", "小节号" },
            { "Music beats and notes", "音乐拍与音符" },
            { "Music reader", "音乐读谱器" },
            { "Musical part was not changed.", "乐谱声部未更改。" },
            { "No compatible chord-bar chart or six-string tab was found. ", "未找到兼容的和弦小节谱或六弦谱。" },
            { "No composition is open. Choose New score to create one.", "没有打开的作曲。请选择“新建乐谱”创建一个。" },
            { "No playable reading was imported. Ctrl+Shift+B reports the problem; F2 finds another version; Ctrl+1 reviews the extracted text.", "未导入可播放的读谱。按 Ctrl+Shift+B 报告问题；按 F2 查找另一版本；按 Ctrl+1 检查提取的文本。" },
            { "No readable positions. Open a compatible file or copy its chord chart. Press F2 for examples.", "没有可读位置。请打开兼容文件或复制其和弦谱。按 F2 查看示例。" },
            { "No verified music positions were imported from this PDF.", "未从此 PDF 导入已核实的音乐位置。" },
            { "Open a chart before playing.", "请先打开一份谱表再播放。" },
            { "Open music and select a score position first.", "请先打开音乐并选择一个乐谱位置。" },
            { "PARTIAL PDF IMPORT: Read ", "部分 PDF 导入：读取 " },
            { "PDF reading selection canceled. The previous reading is unchanged.", "PDF 读谱选择已取消。之前的读谱未更改。" },
            { "Paste a compatible chord-bar chart or six-string tab, then press Ctrl+Enter.", "请粘贴兼容的和弦小节谱或六弦谱，然后按 Ctrl+Enter。" },
            { "Paste chord bars or six-string tab text, then press Ctrl+Enter. Press F2 for file examples.", "请粘贴和弦小节或六弦谱文本，然后按 Ctrl+Enter。按 F2 查看文件示例。" },
            { "Plain-text tab or chord editor", "纯文本谱或和弦编辑器" },
            { "Playback paused. Press Ctrl+P to resume.", "播放已暂停。按 Ctrl+P 继续。" },
            { "Playback resumed. Press Ctrl+Shift+P to stop.", "播放已继续。按 Ctrl+Shift+P 停止。" },
            { "Playback sound: ", "播放音色：" },
            { "Playback speed ", "播放速度 " },
            { "Playback stopped. Ctrl+P starts from the selected position.", "播放已停止。按 Ctrl+P 从所选位置开始。" },
            { "Please wait for the current file to finish loading before choosing a musical part.", "请等待当前文件加载完成，再选择乐谱声部。" },
            { "Preparing piano playback. Escape cancels.", "正在准备钢琴播放。按 Esc 取消。" },
            { "Saved PDF repair could not be opened. ", "无法打开已保存的 PDF 修复。" },
            { "Saved description text file path", "已保存的描述文本文件路径" },
            { "Saved reading path copied. Press Ctrl+5 to read it again.", "已复制已保存的读谱路径。按 Ctrl+5 再次读取。" },
            { "SpeakTab - Written ChatGPT questions", "SpeakTab——书面 ChatGPT 问题" },
            { "Text file loaded for reading. Ctrl+1 returns to the complete text.", "文本文件已加载以供阅读。按 Ctrl+1 返回完整文本。" },
            { "Text loaded for reading. No chord, fret, or measure positions were found.", "文本已加载，可以开始阅读。未找到和弦、品或小节位置。" },
            { "Text loaded for reading. No chord, fret, or measure positions were found. Ctrl+1 reads the complete text.", "文本已加载，可以开始阅读。未找到和弦、品或小节位置。按 Ctrl+1 阅读完整文本。" },
            { "Text only, read only", "仅文本，只读" },
            { "The chord guide is loaded. Use Up and Down Arrow to move by beat.", "和弦指南已加载。请用上/下方向键按拍移动。" },
            { "The description text file could not be created automatically.", "描述文本文件无法自动创建。" },
            { "The tab was read, but its description text file could not be saved. ", "谱已读取，但其描述文本文件无法保存。" },
            { "This PDF may contain real tablature or notation, but the reader could not recover reliable string/fret positions or a chord chart. Extracted text alone is not a successful music import. Use Help > Report a bug (Ctrl+Shift+B), or try a Guitar Pro/MusicXML version.", "此 PDF 可能包含真实谱或记谱，但读谱器无法恢复可靠的弦/品位置或和弦谱。仅提取文本不算成功导入音乐。请使用“帮助 > 报告问题 (Ctrl+Shift+B)”，或尝试 Guitar Pro/MusicXML 版本。" },
            { "This part contains only rests or no playable pitches. Choose a part with notes using Ctrl+T.", "此声部只有休止符或没有可演奏的音高。请用 Ctrl+T 选择一个有音符的声部。" },
            { "Written ChatGPT questions", "书面 ChatGPT 问题" },
            { "no pitched note is supplied at this position.", "此位置未提供带音高的音符。" },
            { "Beats and chords", "拍与和弦" },
            { "Close and stop", "关闭并停止" },
            { "Close answer", "关闭答案" },
            { "Companion chord or lyric sheet...", "配套和弦或歌词谱..." },
            { "Connection status", "连接状态" },
            { "Copy email report", "复制邮件报告" },
            { "Copy original path", "复制原路径" },
            { "Copy path", "复制路径" },
            { "Copy reviewed report", "复制已检查的报告" },
            { "Email bug or test results to the developer...", "将问题或测试结果通过邮件发给开发者..." },
            { "Email report to the developer", "将报告通过邮件发给开发者" },
            { "Enable loop", "启用循环" },
            { "English (E)", "英语 (E)" },
            { "Exact phrases", "确切短语" },
            { "Explanation", "说明" },
            { "Find", "查找" },
            { "Find another version", "查找另一版本" },
            { "Focus ChatGPT question", "聚焦 ChatGPT 问题" },
            { "Forget profile", "忘记档案" },
            { "Increase playback speed automatically after complete loop repetitions", "在完整循环重复后自动提高播放速度" },
            { "Instrument keywords, for website searches", "乐器关键词，用于网站搜索" },
            { "Keep exact current loop endpoints", "保持当前循环端点不变" },
            { "Keep reading open", "保持读谱打开" },
            { "Language / 语言(L)", "语言 / Language(&L)" },
            { "Choose the display language. English, Italian, or Chinese (Simplified). Italian takes effect the next time SpeakTab opens.", "选择显示语言：英文、意大利语或中文（简体）。意大利语将在下次打开 SpeakTab 时生效。" },
            { "Language saved. Close and reopen SpeakTab to apply it.", "语言已保存。关闭并重新打开 SpeakTab 以应用。" },
            { "The language could not be saved. Please try again.", "语言无法保存。请重试。" },
            { "Interface language", "界面语言" },
            { "Leave without saving", "不保存离开" },
            { "Next lesson", "下一课" },
            { "Next step", "下一步" },
            { "Open file...", "打开文件..." },
            { "Open library folder", "打开库文件夹" },
            { "Open repaired score in reader", "在读谱器中打开修复后的乐谱" },
            { "Open score file (1)", "打开乐谱文件(&1)" },
            { "Paste clipboard", "粘贴剪贴板" },
            { "Play from selection", "从所选位置播放" },
            { "Previous lesson", "上一课" },
            { "Previous step", "上一步" },
            { "Read displayed text", "朗读显示的文本" },
            { "Read full answer", "朗读完整答案" },
            { "Read notes with Windows voice (stops AI)", "用 Windows 语音朗读笔记（停止 AI）" },
            { "Read printed sheet locally", "在本地读取印刷乐谱" },
            { "Read this part", "读取此声部" },
            { "Remove reference", "删除参考" },
            { "Repair with AI (optional)", "用 AI 修复（可选）" },
            { "Repaired score format:", "修复后乐谱格式" },
            { "Replay answer", "重播答案" },
            { "Require SpeakTab wake word before reader commands", "在读谱命令前需要 SpeakTab 唤醒词" },
            { "Resume saved reading", "继续已保存的读谱" },
            { "Return to music (keep microphone state)", "返回音乐（保持麦克风状态）" },
            { "Return to song", "返回歌曲" },
            { "Run selected command", "运行所选命令" },
            { "Save in selected format (Z)", "以所选格式保存(&Z)" },
            { "Save problem report", "保存问题报告" },
            { "Save reading", "保存读谱" },
            { "Save report...", "保存报告..." },
            { "Send file to AI for repair (F5)", "发送文件给 AI 修复 (F5)" },
            { "Show in folder", "在文件夹中显示" },
            { "Show linked original in folder", "在文件夹中显示链接的原件" },
            { "Show whole lesson", "显示整课" },
            { "Silence or resume playback announcements", "静音或恢复播放播报" },
            { "Source", "来源" },
            { "Speak command replies with Windows voice (off: screen reader only)", "用 Windows 语音朗读命令回复（关：仅读屏软件）" },
            { "Spoken onboarding", "语音引导" },
            { "Start / apply", "开始/应用" },
            { "Start saved reading over", "重新开始已保存的读谱" },
            { "Stop audio", "停止音频" },
            { "Teacher profile", "教师档案" },
            { "Use latest reading", "使用最新读谱" },
            { "Using tutorials", "使用教程" },
            { "Voice", "语音" },
            { "Voice connection settings", "语音连接设置" },
            { "中文（简体）(Z)", "中文（简体）(Z)" },
            { "\r\n\r\nApp update request saved locally at ", "\r\n\r\n应用更新请求已在本地保存到 " },
            { "\r\n\r\nThe update request could not be saved: ", "\r\n\r\n无法保存更新请求：" },
            { " You can email ", " 你可以自己将报告通过邮件发给 " },
            { " yourself or save the report locally.", "，或在本地保存报告。" },
            { ". Nothing was sent.", "。没有发送任何内容。" },
            { ". The app has not been repaired yet. The report is available to the local request-folder monitor; receipt and a fix are not confirmed.", "。应用尚未修复。报告可供本地请求文件夹监视器读取；是否收到与是否修复均未确认。" },
            { ". No score or tab text was included. This request is queued locally; delivery to the developer has not been confirmed.", "。没有包含乐谱或谱文本。此请求已在本地排队；尚未确认已送达开发者。" },
            { "AI answer failed. ", "AI 回答失败。" },
            { "AI model", "AI 模型" },
            { "Allow AI chord guesses and alternative fingerings, clearly labelled", "允许 AI 和弦猜测与替代指法，并明确标注" },
            { "Answer provider: offline, ChatGPT, OpenAI API, or Claude API", "答案提供方：离线、ChatGPT、OpenAI API 或 Claude API" },
            { "Answer text", "答案文本" },
            { "Anthropic API key for Claude, this session only", "Claude 的 Anthropic API 密钥，仅本次会话" },
            { "Ask or correct this reading", "提问或纠正此读谱" },
            { "Check the source or OCR text with Ctrl+1. You can edit this beat's announcement and full explanation here, then save the correction. The original score is never changed.", "请用 Ctrl+1 检查来源或 OCR 文本。你可以在此编辑本拍的播报与完整说明，然后保存修正。原乐谱永远不会更改。" },
            { "Claude models loaded. Choose one, then Ask or open Voice and chord guide.", "Claude 模型已加载。请选择一个，然后提问或打开“语音与和弦指南”。" },
            { "Close answer and return to your question", "关闭答案并返回你的问题" },
            { "Connected to ChatGPT", "已连接 ChatGPT" },
            { "Correction saved. This beat will use your wording when you reopen the file. The original score was not changed.", "修正已保存。重新打开文件时本拍将使用你的措辞。原乐谱未更改。" },
            { "Could not open an email draft: ", "无法打开邮件草稿：" },
            { "Could not save the problem report. ", "无法保存问题报告。" },
            { "Describe the problem, then save the report or open an email draft.", "请描述问题，然后保存报告或打开邮件草稿。" },
            { "Describe what is wrong with this reading", "描述此读谱有什么问题" },
            { "Editable full explanation for this beat", "本拍可编辑的完整说明" },
            { "Editable short beat announcement", "可编辑的简短拍播报" },
            { "How to handle this reading", "如何处理此读谱" },
            { "Latest answer or request status. F6 opens the full answer.", "最新答案或请求状态。按 F6 打开完整答案。" },
            { "No Claude models were returned for this key.", "此密钥未返回 Claude 模型。" },
            { "No answer is available yet. Return to the question, type it, then press Ctrl+Enter or Ask.", "尚无可用答案。请返回问题，输入后按 Ctrl+Enter 或“提问”。" },
            { "Open a score and select a beat first.", "请先打开乐谱并选择一拍。" },
            { "Open a score first.", "请先打开乐谱。" },
            { "Open an email bug report draft to the developer for review; Alt E", "打开给开发者的邮件问题报告草稿以供检查；Alt E" },
            { "OpenAI API key for this session only", "仅本次会话的 OpenAI API 密钥" },
            { "OpenAI API key, this session only", "OpenAI API 密钥，仅本次会话" },
            { "Opening music automatically saves a reopenable accessible-reading TXT beside it when possible. An identical existing reading is reused. Ctrl+5 reads its path; Ctrl+O can reopen that saved TXT. Ctrl+S saves an explicit copy. Older prose-only reports may require the original music. Save correction here keeps edited wording for this file.", "打开音乐时，会尽可能在旁边自动保存一份可重新打开的无障碍读谱 TXT。如果已有相同的读谱，会重复使用。按 Ctrl+5 读取其路径；按 Ctrl+O 可重新打开该已保存的 TXT。按 Ctrl+S 保存一份显式副本。较旧的纯散文报告可能需要原音乐。在此保存修正会保留此文件的编辑措辞。" },
            { "Pasted reading", "粘贴的读谱" },
            { "Problem report saved locally at ", "问题报告已在本地保存到 " },
            { "Problem report status", "问题报告状态" },
            { "Question about this reading", "关于此读谱的问题" },
            { "Report copied. Paste it into an email to ", "报告已复制。请将其粘贴到发给 " },
            { "This is wrong - find out why", "这是错的——找出原因" },
            { "Type a question, then press Answer question.", "请输入问题，然后按“回答问题”。" },
            { "Update request saved at ", "更新请求已保存到 " },
            { "Waiting for answer - Ask or correct this reading", "正在等待答案——提问或纠正此读谱" },
            { "What is wrong? Add details if you can, then save the problem report. Save keeps a local diagnostic report. Email opens a draft to edenkizer0718@gmail.com for you to review and send, without collecting song contents, source paths, API keys or login details.", "有什么问题？如果可以请添加详情，然后保存问题报告。“保存”会保留一份本地诊断报告。“邮件”会打开一份发给 edenkizer0718@gmail.com 的草稿供你检查与发送，不收集歌曲内容、来源路径、API 密钥或登录详情。" },
            { ". Press Enter to enter this chord, or Tab to choose another pitch to add.", "。按 Enter 输入此和弦，或按 Tab 选择另一音高添加。" },
            { "Beat where the next note begins", "下一音符开始的拍" },
            { "Choose where the first note begins: Measure chooses the measure, and Beat chooses the beat within it. Choose the note and its length, then press Enter to add it to this window and move to the next note. The measure changes automatically when needed. Tab moves between controls. Preview change reviews all the notes entered here; Apply reviewed changes adds them to your score. Ctrl+S saves your work, including unfinished entry.", "请选择首音符开始的位置：小节选择小节，拍选择其中的拍。选择音符及其长度，然后按 Enter 将其加入本窗口并移到下一音符。小节会在需要时自动变化。Tab 在控件之间移动。“预览更改”检查在此输入的全部音符；“应用已检查的更改”将其加入乐谱。Ctrl+S 保存你的工作，包括未完成的输入。" },
            { "Chord notes: ", "和弦音符：" },
            { "Enter notes — SpeakTab composer", "输入音符——SpeakTab 作曲器" },
            { "For one note, choose its letter, accidental and octave, then press Enter. You do not need Add this pitch to chord. For a chord, use Add this pitch to chord for each note that should sound together, then Enter once for the complete chord. For a fretted instrument choose its string-and-fret option in Choose notes by. Ukulele has four strings; its high-G or low-G tuning is set in Part settings.", "对于一个音符，请选择其字母、变音记号与八度，然后按 Enter。不需要“将此音高加入和弦”。对于和弦，请对每个应同时发声的音符使用“将此音高加入和弦”，然后按一次 Enter 完成整个和弦。对于品乐器，请在“选择音符方式”中选择其弦与品选项。尤克里里有四根弦；其高 G 或低 G 调弦在“声部设置”中设定。" },
            { "How lyrics attach", "歌词如何附加" },
            { "Last entered note removed. ", "已删除上次输入的音符。" },
            { "Leave 1 for an ordinary melody or chord, including 1 on each piano staff. Another line is only needed when notes on the SAME staff overlap with different lengths. Optional example: hold a whole-note C on line 1 while four quarter notes move above it on line 2. It is not a different instrument or speaking voice.", "普通旋律或和弦请留 1，包括每个钢琴谱表上的 1。只有当同一谱表上的音符以不同长度重叠时才需要另一行。可选示例：在第 1 行保持一个全音符 C，同时在第 2 行上方移动四个四分音符。它不是不同的乐器或说话声音。" },
            { "Next note: measure ", "下一音符：小节 " },
            { "One note or a chord", "一个音符或一个和弦" },
            { "Percussion sound", "打击乐音色" },
            { "Pitch letter and octave", "音高字母与八度" },
            { "The symbol writes a chord name above this position. Choose the played notes or strings separately if you want to hear the chord.", "该符号在此位置上方写一个和弦名。如果你想听到和弦，请另外选择演奏的音符或弦。" },
            { "Type the word sung on this note, then Enter records the note and its lyric together. Leave blank for an instrumental note or a later note carrying the same held syllable. A chord receives one lyric, not a copy on each pitch. Normally keep verse 1 and complete word. For an optional two-note example, Hel is first syllable and lo is last syllable. Lyrics are written into MusicXML; playback is wordless. After applying music, Ctrl+L edits any verse on a selected note.", "请输入在此音符上唱的词，然后按 Enter 同时记录音符与其歌词。器乐音符或承载同一保持音节的后续音符请留空。一个和弦只配一句歌词，而不是每个音高复制一句。通常保持第 1 段与完整词。可选的两音符示例：Hel 是首音节，lo 是末音节。歌词写入 MusicXML；播放是无词的。应用音乐后，按 Ctrl+L 编辑所选音符上的任何段。" },
            { "What a chord symbol does", "和弦符号的作用" },
            { "When another rhythm line is needed", "何时需要另一节奏线" },
            { "Additional request (optional):", "附加请求（可选）：" },
            { "Attach the original file. The request already includes its file details.", "请附上原文件。请求中已包含其文件详情。" },
            { "Attach the original reference and the existing score you chose.", "请附上原参考资料与你选择的已有乐谱。" },
            { "Attachment paths copied. Paste them in the Windows upload dialog File name field.\r\n", "附件路径已复制。请将其粘贴到 Windows 上传对话框的“文件名”字段中。\r\n" },
            { "Automatic", "自动" },
            { "ChatGPT task", "ChatGPT 任务" },
            { "ChatGPT task:", "ChatGPT 任务：" },
            { "Choose an existing score to correct", "选择要修正的已有乐谱" },
            { "Choose existing score...", "选择已有乐谱..." },
            { "Choose original...", "选择原件..." },
            { "Choose the existing score you want to correct.", "请选择要修正的已有乐谱。" },
            { "Choose the new returned copy.", "请选择新的返回副本。" },
            { "Choose the original file.", "请选择原文件。" },
            { "Choose the original music file", "选择原音乐文件" },
            { "Choose the returned MusicXML, Guitar Pro or text file", "选择返回的 MusicXML、Guitar Pro 或文本文件" },
            { "Convert original file", "转换原文件" },
            { "Copy attachment paths", "复制附件路径" },
            { "Copy original file path", "复制原文件路径" },
            { "Copy request and open website", "复制请求并打开网站" },
            { "Copy request for local ChatGPT Work", "复制请求以供本地 ChatGPT Work 使用" },
            { "Correct previous ChatGPT result", "修正之前的 ChatGPT 结果" },
            { "Could not copy the attachment paths: ", "无法复制附件路径：" },
            { "Could not copy the path: ", "无法复制路径：" },
            { "Could not copy: ", "无法复制：" },
            { "Could not open ChatGPT: ", "无法打开 ChatGPT：" },
            { "Could not open the attachment folder: ", "无法打开附件文件夹：" },
            { "Could not prepare the files: ", "无法准备文件：" },
            { "Earlier reading details were unavailable. Compare the selected existing score directly against the original.", "早期读谱详情不可用。请将所选已有乐谱直接对照原件比较。" },
            { "Existing score for correction", "用于修正的已有乐谱" },
            { "Existing score:", "已有乐谱：" },
            { "Files to attach", "要附加的文件" },
            { "Guitar Pro plus MusicXML", "Guitar Pro 加 MusicXML" },
            { "If in-app ChatGPT repair takes too long, these prepared prompts on the ChatGPT website may be quicker. Choose the original, copy the request, attach it, then open the returned score.", "如果应用内 ChatGPT 修复耗时太长，ChatGPT 网站上这些准备好的提示可能更快。请选择原件、复制请求、附上它，然后打开返回的乐谱。" },
            { "Included file details", "包含的文件详情" },
            { "MusicXML", "MusicXML" },
            { "Open attachment folder", "打开附件文件夹" },
            { "Open returned file...", "打开返回的文件..." },
            { "Original file path copied. In ChatGPT's upload dialog, paste it into File name and choose Open.", "原文件路径已复制。在 ChatGPT 的上传对话框中，请将其粘贴到“文件名”并选择“打开”。" },
            { "Original file:", "原文件：" },
            { "Original score", "原乐谱" },
            { "Prepare files", "准备文件" },
            { "Repair a score in ChatGPT", "在 ChatGPT 中修复乐谱" },
            { "Repair an existing MusicXML", "修复已有 MusicXML" },
            { "Repair prompt", "修复提示" },
            { "Request copied. In the ChatGPT app choose Work and Work locally, then paste. The request names the original file and output folder.", "请求已复制。在 ChatGPT 应用中选择 Work 与 Work locally，然后粘贴。请求中注明了原文件与输出文件夹。" },
            { "Score repair request", "乐谱修复请求" },
            { "Text for chord, lyric or number charts", "用于和弦、歌词或数字谱的文本" },
            { "The returned score is preserved. Format conversion failed: ", "返回的乐谱已保留。格式转换失败：" },
            { "Audio stopped. Select Read displayed text to hear the current lesson.", "音频已停止。请选择“朗读显示的文本”收听当前课程。" },
            { "Braille music checked exercises", "盲文音乐检查练习" },
            { "Braille music reading lessons", "盲文音乐阅读课程" },
            { "Checked practice exercises", "检查练习" },
            { "Choose a reading or composing lesson from the list, or use the Braille music lesson and exercise buttons below. Written lessons explain steps without checking your work; checked exercises check your result. Return to SpeakTab to try a step, then come back for the expected result and recovery advice.", "请从列表中选择阅读或作曲课程，或使用下方盲文音乐课程与练习按钮。书面课程只讲解步骤，不检查你的作业；检查练习会检查你的结果。请返回 SpeakTab 尝试一步，然后回来查看预期结果与恢复建议。" },
            { "Close tutorials", "关闭教程" },
            { "Lesson audio stopped.", "课程音频已停止。" },
            { "Open the 22 Braille music reading lessons. Closing them returns to this Guided tutorials window and keeps your selected topic.", "打开 22 节盲文音乐阅读课程。关闭后返回此“引导教程”窗口，并保留所选主题。" },
            { "Open the 23 interactive Braille music exercises. Closing them returns to this Guided tutorials window and keeps your selected topic.", "打开 23 个交互式盲文音乐练习。关闭后返回此“引导教程”窗口，并保留所选主题。" },
            { "Opens the separate exercises. Your guided topic stays selected.", "打开单独的练习。你的引导主题保持选中。" },
            { "Read with a screen reader's text navigation or read-all command, or a Braille display; Read displayed text uses Windows voice", "请用读屏软件的文本导航或全文朗读命令，或盲文显示器阅读；“朗读显示的文本”使用 Windows 语音" },
            { "Reading and composing written lessons are together. Braille music reading lessons and checked exercises have their own buttons after the lesson text.", "阅读与作曲书面课程在一起。盲文音乐阅读课程与检查练习在课程文本后有各自的按钮。" },
            { "SpeakTab - Guided tutorials", "SpeakTab - 引导教程" },
            { "Stop tutorial audio", "停止教程音频" },
            { "Tutorial audio status", "教程音频状态" },
            { "Tutorial steps", "教程步骤" },
            { "Tutorial topics", "教程主题" },
            { "Windows voice could not read this lesson. ", "Windows 语音无法朗读本课。" },
            { ". The saved Text reading can still open.", "。已保存的 Text 读谱仍可打开。" },
            { "Copy the recorded path of the linked original music file, even if the file has moved.", "复制已记录的链接原音乐文件路径，即使该文件已移动。" },
            { "Could not copy linked original path: ", "无法复制链接原路径：" },
            { "Could not show linked original in its folder: ", "无法在文件夹中显示链接的原件：" },
            { "Current reference: ", "当前参考：" },
            { "Keep the open score as your main reading. Add reference file attaches one separate tab, score, chord sheet or lyric sheet for written ChatGPT or the live AI teacher to compare. The reference may supply notes, chord names, lyrics, sections or directions missing from the score. SpeakTab does not merge the files or line up their measures. Check key, capo, tuning, part and section order before relying on a difference. Save the reading as Text with Ctrl+S to keep the reference.\r\n\r\n", "请将打开的乐谱作为你的主要读谱。“添加参考文件”会附加一份单独的谱、乐谱、和弦谱或歌词谱，供书面 ChatGPT 或实时 AI 教师对照比较。参考资料可能提供乐谱中缺少的音符、和弦名、歌词、段落或指示。SpeakTab 不合并文件，也不对其小节对齐。请在依赖差异前检查调、变调夹、调弦、声部与段落顺序。请用 Ctrl+S 将读谱另存为 Text 以保留参考。\r\n\r\n" },
            { "Linked original is missing from its recorded path: ", "链接的原件在其记录的路径中缺失：" },
            { "Linked original path copied: ", "链接的原路径已复制：" },
            { "Main score and reference file explanation", "主乐谱与参考文件说明" },
            { "Manage reference file", "管理参考文件" },
            { "My readings", "我的读谱" },
            { "No lesson summary saved for this song.", "此歌曲没有保存的课程摘要。" },
            { "No saved readings yet. Close this window, open an original music file with Ctrl+O, and press Ctrl+S when you want to keep its fresh reading. The next saved arrangement will appear here.", "尚无已保存的读谱。请关闭此窗口，用 Ctrl+O 打开一份原音乐文件，并在想保留其新读谱时按 Ctrl+S。下一次保存的编排将出现在这里。" },
            { "No separate reference attached.", "未附加单独参考。" },
            { "Practice history was not updated: ", "练习历史未更新：" },
            { "Previous lesson summary", "上一课摘要" },
            { "Reading was not saved: ", "读谱未保存：" },
            { "Reference could not attach: ", "参考无法附加：" },
            { "Reference removed from this reading. Save with Ctrl+S to remember its removal. No original files deleted.", "已从此读谱中删除参考。请用 Ctrl+S 保存以记住此次删除。未删除任何原文件。" },
            { "Save current reading", "保存当前读谱" },
            { "Save current reading question", "保存当前读谱询问" },
            { "Saved reading path copied. ", "已保存读谱的路径已复制。" },
            { "Saved reading status", "已保存读谱状态" },
            { "Saved readings folder was not changed: ", "已保存读谱文件夹未更改：" },
            { "Saved songs and arrangements", "已保存的歌曲与编排" },
            { "Show the music source that was linked when this reading was saved. The source may be unavailable if it has moved.", "显示保存此读谱时链接的音乐来源。如果已移动，该来源可能不可用。" },
            { "Show the selected saved Text reading in File Explorer. This is the copy that reopens with its chosen part and reading state.", "在文件资源管理器中显示所选已保存的 Text 读谱。这是与所选声部和读谱状态一起重新打开的副本。" },
            { "Close command palette", "关闭命令面板" },
            { "Command palette results", "命令面板结果" },
            { "Command result count", "命令结果计数" },
            { "Each row gives the command, its keyboard key when available, and its menu. Enter runs a menu command. Tab reads the details.", "每行给出命令、其可用时的键盘按键及其菜单。按 Enter 运行菜单命令。按 Tab 阅读详情。" },
            { "Search commands, keyboard shortcuts, and menu paths", "搜索命令、键盘快捷键与菜单路径" },
            { "Selected command details", "所选命令详情" },
            { "SpeakTab command palette", "SpeakTab 查找命令" },
            { "Type a command, key, or menu name. Results include every main-menu action and contextual keyboard keys. Up and Down choose a result; Enter runs a menu action. Escape closes this window.", "请输入命令、按键或菜单名。结果包含每个主菜单操作与上下文键盘按键。上/下选择结果；Enter 运行菜单操作。Esc 关闭此窗口。" },
            { "Type words or a key such as Ctrl+Alt+L. Press Down Arrow for results, or Enter to run the first result.", "请输入词语或按键，如 Ctrl+Alt+L。按向下方向键查看结果，或按 Enter 运行第一个结果。" },
            { "Answer the ChatGPT question here. Enter sends your reply; Shift+Enter starts a new line. F6 reads the question again.", "请在此回答 ChatGPT 的问题。按 Enter 发送回复；Shift+Enter 开始新行。按 F6 再次朗读问题。" },
            { "ChatGPT composition replies and questions", "ChatGPT 作曲回复与问题" },
            { "ChatGPT conversation. F6 reads the latest reply or question; use Ctrl+Home to read from the beginning. F5 focuses your answer to a question. Enter in Your reply to ChatGPT sends it; Shift+Enter inserts a new line. Proposed music still needs Review changes and Apply.", "ChatGPT 对话。按 F6 朗读最新回复或问题；用 Ctrl+Home 从头阅读。按 F5 聚焦你对问题的回答。在“你给 ChatGPT 的回复”中按 Enter 发送；Shift+Enter 插入新行。提议的音乐仍需“检查更改”与“应用”。" },
            { "ChatGPT has a question. F6 reads it; F5 focuses Your reply to ChatGPT. Enter in that box sends your reply. Your score is unchanged.", "ChatGPT 有问题。按 F6 朗读；按 F5 聚焦“你给 ChatGPT 的回复”。在该框中按 Enter 发送回复。你的乐谱未更改。" },
            { "ChatGPT replied without proposing a score change. F6 reads the reply. Your applied score is unchanged.", "ChatGPT 已回复，但未提议乐谱更改。按 F6 朗读回复。你已应用的乐谱未更改。" },
            { "Conversation cleared. Your original description and applied score are kept. Edit the description and choose Interpret with ChatGPT.", "对话已清除。你的原始描述与已应用的乐谱已保留。请编辑描述并选择“用 ChatGPT 解释”。" },
            { "Interpretation cancelled. Your question and unsent reply are kept; the score is unchanged.", "解释已取消。你的问题与未发送的回复已保留；乐谱未更改。" },
            { "Interpreting your request. Your score and request are sent to the selected ChatGPT model. Stop cancels; nothing is applied automatically.", "正在解释你的请求。你的乐谱与请求将发送给所选 ChatGPT 模型。按“停止”可取消；不会自动应用任何内容。" },
            { "No ChatGPT question is waiting. Describe a new request and choose Interpret with ChatGPT. F6 reads the last reply.", "没有等待的 ChatGPT 问题。请描述新请求并选择“用 ChatGPT 解释”。按 F6 朗读上一条回复。" },
            { "No composer reply yet. Describe your music on Enter music and choose Interpret with ChatGPT.", "尚无作曲回复。请在“输入音乐”中描述你的音乐并选择“用 ChatGPT 解释”。" },
            { "No question is waiting. Describe your music on Enter music and choose Interpret with ChatGPT.", "没有等待的问题。请在“输入音乐”中描述你的音乐并选择“用 ChatGPT 解释”。" },
            { "Send reply to ChatGPT (Enter in reply box)", "发送回复给 ChatGPT（在回复框中按 Enter）" },
            { "Sending your reply with the original request and earlier questions. Nothing is applied automatically.", "正在发送你的回复与原始请求及先前问题。不会自动应用任何内容。" },
            { "Start a new composition request", "开始新的作曲请求" },
            { "The composer conversation is full. Start a new composition request to continue.", "作曲对话已满。请开始新的作曲请求以继续。" },
            { "Your reply to ChatGPT", "你给 ChatGPT 的回复" },
            { "Your reply to ChatGPT (F5; Enter sends)", "你给 ChatGPT 的回复（F5；按 Enter 发送）" },
            { "All source measures are available during navigation.", "导航期间所有原小节均可用。" },
            { "Bookmarks unavailable: ", "书签不可用：" },
            { "Close compact notation key, Alt+C", "关闭简谱调号，Alt+C" },
            { "Compact notation key", "简谱调号" },
            { "Could not save personal note: ", "无法保存个人笔记：" },
            { "Could not save practice position: ", "无法保存练习位置：" },
            { "Current score notation key", "当前乐谱调号" },
            { "Delete selected bookmark", "删除所选书签" },
            { "Empty measures skipped during normal navigation. Original numbers and playback timing are preserved; use the measure selector or Ctrl+G to inspect any source measure.", "正常导航期间跳过空小节。原始编号与播放时值保留；请用小节选择器或 Ctrl+G 检查任何原小节。" },
            { "Go to bookmark", "转到书签" },
            { "No bookmarks for this version of the file.", "此版本文件没有书签。" },
            { "No bookmarks yet. Use Bookmark this position.", "尚无书签。请使用“为此位置加书签”。" },
            { "Open a music file from disk and select a position before adding notes.", "请先从磁盘打开音乐文件并选择一个位置，再添加笔记。" },
            { "Open music before choosing a loop.", "请选择循环前先打开音乐。" },
            { "Open music to review its import summary.", "请打开音乐以查看其导入摘要。" },
            { "Personal note: ", "个人笔记：" },
            { "Personal practice note", "个人练习笔记" },
            { "Practice position saved for this file, if available.", "此文件的练习位置已保存（如果可用）。" },
            { "Restored saved practice position. ", "已恢复保存的练习位置。" },
            { "Save note", "保存笔记" },
            { "Saved bookmarks", "已保存的书签" },
            { "Saved bookmarks by measure and beat", "按小节与拍保存的书签" },
            { "Saved practice position unavailable: ", "保存的练习位置不可用：" },
            { "Exact voice command phrases", "确切语音命令短语" },
            { "Heard: ", "听到：" },
            { "Voice control feedback is text only; use your screen reader controls to stop reading. Voice control remains ", "语音控制反馈仅为文本；请用读屏软件控件停止朗读。语音控制仍" },
            { "Voice control feedback uses the screen reader only", "语音控制反馈仅使用读屏软件" },
            { "Voice control lets you operate SpeakTab by speaking supported commands into your microphone. Use it when your hands are on your instrument: move to a measure, play or stop music, change speed, set a loop or request a description. Results appear as text for your screen reader or Braille display; Voice control adds no separate app voice. Press Ctrl+Alt+L or choose Start listening; read the status to confirm. Say what can I say for suggestions, then next for more. Exact phrases lists all commands. Stop listening turns Voice control off; Return to music keeps its state. AI teacher is separate: F8 starts it, F9 ends it. F12 silences or resumes automatic note, beat and measure announcements during playback; music and teacher speech continue.", "语音控制让你通过对麦克风说出支持的命令来操作 SpeakTab。在双手放在乐器上时使用它：移到某小节、播放或停止音乐、更改速度、设置循环或请求描述。结果以文本形式显示，供读屏软件或盲文显示器阅读；语音控制不添加单独的应用语音。按 Ctrl+Alt+L 或选择“开始监听”；请阅读状态确认。说 what can I say 查看建议，然后说 next 查看更多。“确切短语”列出全部命令。“停止监听”关闭语音控制；“返回音乐”保持其状态。AI 教师是单独的：按 F8 启动，按 F9 结束。按 F12 在播放期间静音或恢复自动音符、拍与小节播报；音乐与教师语音继续。" },
            { "Voice control off.\r\n\r\n", "语音控制已关闭。\r\n\r\n" },
            { "Voice control status, exact phrases, and current reading", "语音控制状态、确切短语与当前读谱" },
            { "Wake word changed for this session; could not save: ", "唤醒词已为本次会话更改；无法保存：" },
            { "off.", "关。" },
            { "on.", "开。" },
            { ". Your message and score remain available.", "。你的消息与乐谱仍可用。" },
            { "A repair-conversation reply is still pending. Your new message remains in its field.", "修复对话的回复仍在等待中。你的新消息仍在其字段中。" },
            { "Choose the original file and a repair model before sending a message.", "请先选择原文件与修复模型，再发送消息。" },
            { "Conversation remains in this window, but its recovery copy could not be saved: ", "对话仍保留在此窗口，但其恢复副本无法保存：" },
            { "Describe what seems wrong in Message to ChatGPT repair (F8), then choose this correction action.", "请在“给 ChatGPT 修复的消息（F8）”中描述似乎哪里不对，然后选择此修正操作。" },
            { "Message to ChatGPT repair, F8", "给 ChatGPT 修复的消息，F8" },
            { "Repair conversation, F7", "修复对话，F7" },
            { "Repair score using conversation (Ctrl+Shift+Enter)", "使用对话修复乐谱 (Ctrl+Shift+Enter)" },
            { "Return to score, keep repair open (Ctrl+2)", "返回乐谱，保持修复打开 (Ctrl+2)" },
            { "Saved score progress is intact; the conversation recovery copy could not be read: ", "已保存的乐谱进度完好；对话恢复副本无法读取：" },
            { "Send repair message (Ctrl+Enter)", "发送修复消息 (Ctrl+Enter)" },
            { "The conversation reply could not complete: ", "对话回复无法完成：" },
            { "The conversation request stopped. The message, score and received repair passages are retained.", "对话请求已停止。消息、乐谱与已收到的修复段落均已保留。" },
            { "You requested score correction", "你请求了乐谱修正" },
            { "\r\nTab to feel the answer cells.", "\r\n按 Tab 感受答案方。" },
            { "Braille music course", "盲文音乐课程" },
            { "Braille music display line", "盲文音乐显示行" },
            { "Braille music entry", "盲文音乐输入" },
            { "Braille music feedback", "盲文音乐反馈" },
            { "Braille music lesson", "盲文音乐课程" },
            { "Example answer in numbered dots. ", "以数字点表示的示例答案。" },
            { "Lesson and practice instructions", "课程与练习说明" },
            { "Play the last complete note as you type", "输入时播放上一个完整音符" },
            { "Press F, D, S, J, K and L together for dots 1 through 6. Release them to enter the cell.", "请同时按 F、D、S、J、K、L 对应第 1 至 6 点。松开它们输入该方。" },
            { "Read 22 Braille music lessons", "阅读 22 节盲文音乐课程" },
            { "Read 22 Braille music lessons...", "阅读 22 节盲文音乐课程..." },
            { "Signs in this lesson", "本课符号" },
            { "Turn on if the display sends computer Braille characters. Leave off for numbered dots or Unicode cells.", "如果显示器发送计算机盲文字符，请打开。数字点或 Unicode 方请保持关闭。" },
            { "Use computer Braille display", "使用计算机盲文显示器" },
            { "Use computer Braille input", "使用计算机盲文输入" },
            { "Use six-key Braille input", "使用六键盲文输入" },
            { " harmonic. The touch and sounding pitch are retained; no change is applied until Apply.", " 泛音。触弦与发声音高已保留；在“应用”之前不应用任何更改。" },
            { "Add a guitar harmonic", "添加吉他泛音" },
            { "Add the explicitly chosen ", "添加明确选择的 " },
            { "Choose a Guitar, Bass or Ukulele part before adding a harmonic.", "请先选择吉他、低音或尤克里里声部，再添加泛音。" },
            { "Harmonic base fret", "泛音基品" },
            { "Harmonic duration", "泛音时值" },
            { "Harmonic notes", "泛音音符" },
            { "Harmonic string", "泛音弦" },
            { "Harmonic touching fret", "泛音触弦品" },
            { "Harmonic type", "泛音类型" },
            { "Natural: base fret 0. Artificial: fret the base note. Touch 12, 7, 19, 5 or 24 frets above that base. Frets are relative to the capo. The sounding pitch is calculated; playback uses a harmonic sample approximation. This adds one note at the current measure and beat. Review before Apply.", "自然泛音：基品 0。人工泛音：按住基音。在该基音上方 12、7、19、5 或 24 品处触弦。品相对于变调夹。发声音高由计算得出；播放使用泛音采样近似。这会在当前小节与拍添加一个音符。请在“应用”前检查。" },
            { "Preview harmonic", "预览泛音" },
            { "ChatGPT answer model", "ChatGPT 答案模型" },
            { "Close chat (Escape)", "关闭聊天 (Esc)" },
            { "Close chat, Escape", "关闭聊天，Esc" },
            { "Complete SpeakTab's ChatGPT account sign-in in your browser for written questions and in-app repair.", "请在浏览器中完成 SpeakTab 的 ChatGPT 账户登录，以使用书面问题与应用内修复。" },
            { "Connect ChatGPT for questions and repair (F4)", "连接 ChatGPT 以提问与修复 (F4)" },
            { "Connected, but no models returned. Refresh models or reconnect.", "已连接，但未返回模型。请刷新模型或重新连接。" },
            { "Conversation", "对话" },
            { "Loading written ChatGPT models…", "正在加载书面 ChatGPT 模型..." },
            { "Press F4 to connect written ChatGPT questions first.", "请先按 F4 连接书面 ChatGPT 问题。" },
            { "Return to score (Ctrl+2)", "返回乐谱 (Ctrl+2)" },
            { "Return to score, Control 2", "返回乐谱，Ctrl 2" },
            { "Silence ChatGPT speech", "静音 ChatGPT 语音" },
            { "Speech controls", "语音控件" },
            { "Written ChatGPT account connected. Loading models…", "书面 ChatGPT 账户已连接。正在加载模型..." },
            { "Written ChatGPT account connection status", "书面 ChatGPT 账户连接状态" },
            { "Written ChatGPT connected: ", "书面 ChatGPT 已连接：" },
            { "Search tabs, chord charts and notation scores by artist or title. Checked music opens in SpeakTab; labeled website results open in your browser.", "按艺术家或标题搜索谱、和弦谱与乐谱。已核对的音乐在 SpeakTab 中打开；标为网站结果的在浏览器中打开。" },
            { "&Artist or composer, optional:", "艺术家或作曲家（可选）(&A)：" },
            { "&Artist, optional:", "艺术家（可选）(&A)：" },
            { "Piece or song &title, optional:", "乐曲或歌曲标题（可选）(&T)：" },
            { "&Song title, optional:", "歌曲标题（可选）(&S)：" },
            { "&Source filter:", "来源筛选(&S)：" },
            { "&Material:", "材料(&M)：" },
            { "&Search now", "立即搜索(&S)" },
            { "&Browse selected website", "浏览所选网站(&B)" },
            { "&Ultimate Guitar in browser", "在浏览器中打开 Ultimate Guitar(&U)" },
            { "AI search selected &site", "AI 搜索所选网站(&S)" },
            { "&Download and open", "下载并打开(&D)" },
            { "AI: find this &file", "AI：查找此文件(&F)" },
            { "Paste page &address", "粘贴页面地址(&A)" },
            { "Open Songs &folder", "打开歌曲文件夹(&F)" },
            { "&Open selected page", "打开所选页面(&O)" },
            { "Sign in on &site", "在网站上登录(&S)" },
            { "Paste page &text", "粘贴页面文本(&T)" },
            { "Open downloaded &file", "打开已下载文件(&F)" },
            { "Read downloaded &sheet music", "读已下载乐谱(&S)" },
            { "&Close", "关闭(&C)" },
            { "Open source in browser (&D)", "在浏览器中打开来源 (&D)" },
            { "View access or purchase page (&D)", "查看访问或购买页面 (&D)" },
            { "Retry this &download", "重试下载(&D)" },
            { "{0} import-checked music result.", "{0} 个已核对可导入音乐结果。" },
            { "{0} import-checked music results.", "{0} 个已核对可导入音乐结果。" },
            { "{0} browser search option ready now.", "{0} 个浏览器搜索选项已就绪。" },
            { "{0} browser search options ready now.", "{0} 个浏览器搜索选项已就绪。" },
            { "Still checking {0} search source.", "仍在检查 {0} 个搜索来源。" },
            { "Still checking {0} search sources.", "仍在检查 {0} 个搜索来源。" },
            { "{0} lookups were incomplete or unavailable; details follow.", "{0} 次查找未完成或不可用；详情见下。" },
            { "No importable music was confirmed. Nothing was downloaded and no website was opened. Check the spelling or choose a labeled Website page result. A failed lookup does not mean the music is unavailable; details follow.", "未确认可导入的音乐。没有下载任何内容，也没有打开任何网站。请检查拼写，或选择标为网站页面的结果。一次查找失败并不意味着音乐不可用；详情见下。" },
            { "No importable music was confirmed. Nothing was downloaded and no website was opened. Check the artist and title spelling, try Guided search with AI, or explicitly choose Ultimate Guitar in browser. A failed lookup does not mean the song is unavailable; details follow.", "未确认可导入的音乐。没有下载任何内容，也没有打开任何网站。请检查艺术家与标题的拼写，尝试用 AI 引导搜索，或明确选择在浏览器中打开 Ultimate Guitar。一次查找失败并不意味着这首歌不可用；详情见下。" },
            { "{0} candidate pages were excluded by the song match, material, access, incomplete coverage or import checks.", "{0} 个候选页面因歌曲匹配、材料、访问、覆盖不完整或导入检查被排除。" },
            { "Guided search with AI is available by button. General web search is available only through AI search the web. Verified music counts are arrangements, including alternate versions.", "可按按钮使用 AI 引导搜索。一般网页搜索只能通过“AI 搜索网页”使用。已核对的音乐计数为编曲数，包括不同版本。" },
            { "Beat attributes (Tab from the score):", "拍属性（从乐谱按 Tab）：" },
            { "Tabs and chord charts", "谱与和弦谱" },
            { "Tabs only", "仅谱" },
            { "Chord charts only", "仅和弦谱" },
            { "All music, including notation scores", "全部音乐包括乐谱" },
            { "Read score in SpeakTab (Ctrl+Alt+Enter)", "在 SpeakTab 中读乐谱 (Ctrl+Alt+Enter)" },
            { "Return to Reader (Ctrl+2)", "返回读谱器 (Ctrl+2)" },
            { "Composer commands (Ctrl+K)", "作曲命令 (Ctrl+K)" },
            { "New score (Ctrl+Shift+N)", "新建乐谱 (Ctrl+Shift+N)" },
            { "Open... (Ctrl+O)", "打开... (Ctrl+O)" },
            { "Save project (Ctrl+S)", "保存工程 (Ctrl+S)" },
            { "Opens the applied score for normal reading and playback.", "打开已应用的乐谱以正常阅读与播放。" },
            { "Applied score reading is first in the Tab order. Left and Right Arrow move between written positions; Up and Down Arrow choose simultaneous notes or staves; Ctrl+Page Up and Ctrl+Page Down move by measure. Ctrl+Alt+G focuses the music. Ctrl+Shift+T opens Time and key signature.", "已应用乐谱朗读在 Tab 顺序中排第一。左/右方向键在书面位置之间移动；上/下方向键选择同时发声的音符或五线谱；Ctrl+Page Up 和 Ctrl+Page Down 按小节移动。Ctrl+Alt+G 聚焦音乐。Ctrl+Shift+T 打开拍号与调号。" },
            { "Ctrl+E opens note selection. Ctrl+D focuses local music description. Starting position and options opens the entry defaults. Alt+I invokes optional ChatGPT help.", "按 Ctrl+E 打开音符选择。按 Ctrl+D 聚焦本地音乐描述。“起始位置与选项”打开输入默认值。按 Alt+I 调用可选的 ChatGPT 帮助。" },
            { "Read the proposed change. Ctrl+Shift+Enter applies it; Discard proposal leaves the score unchanged.", "请阅读提议的更改。按 Ctrl+Shift+Enter 应用；“放弃提议”保持乐谱不变。" },
            { "Optional ChatGPT conversation, shown only after Alt+I or another deliberate question.", "可选的 ChatGPT 对话，仅在按 Alt+I 或主动提问后显示。" },
            { "Time and key signature (Ctrl+Shift+T)", "拍号与调号 (Ctrl+Shift+T)" },
            { "Score tools", "乐谱工具" },
            { "Open settings, parts, measures and expression controls. From Applied score reading, press Tab twice, then Space; Tab reaches Score settings first.", "打开设置、声部、小节与表情控件。从“已应用乐谱朗读”按两次 Tab，再按空格；Tab 首先到达“乐谱设置”。" },
            { "Score settings", "乐谱设置" },
            { "Add part", "添加声部" },
            { "Part settings", "声部设置" },
            { "Remove part", "删除声部" },
            { "Expression over passage", "段落表情" },
            { "Guitar or ukulele pattern", "吉他或尤克里里音型" },
            { "String or harp markings", "弦乐或竖琴标记" },
            { "Add notes or rest (Ctrl+E)", "添加音符或休止符 (Ctrl+E)" },
            { "Edit selected event (Enter in list)", "编辑所选事件（在列表中按 Enter）" },
            { "Delete selected event", "删除所选事件" },
            { "Lyrics at selected note", "所选音符的歌词" },
            { "Copy lyrics to aligned voices", "复制歌词到对齐的声部" },
            { "Starting position and options", "起始位置与选项" },
            { "Choose notes and rhythm (Ctrl+E) for direct note entry, or describe music here and press Ctrl+Enter to preview the wording.", "要直接输入音符，请选择“选择音符与节奏 (Ctrl+E)”，或在此描述音乐并按 Ctrl+Enter 预览措辞。" },
            { "Applied score reading — Tab here from Describe music", "已应用乐谱朗读——从“描述音乐”按 Tab 到这里" },
            { "Preview described music (Ctrl+Enter)", "预览所描述的音乐 (Ctrl+Enter)" },
            { "&Interpret with ChatGPT (optional, Alt+I)", "用 ChatGPT 解释（可选，Alt+I）(&I)" },
            { "Enter music", "输入音乐" },
            { "Review changes", "审核更改" },
            { "Describe music to add or change. Ctrl+Enter previews it; Ctrl+Shift+Enter applies the reviewed change.", "请描述要添加或更改的音乐。按 Ctrl+Enter 预览；按 Ctrl+Shift+Enter 应用已审核的更改。" },
            { "Applied score reading. Left and Right Arrow move through written positions; Up and Down Arrow choose simultaneous notes or staves; Ctrl+Page Up and Ctrl+Page Down move by measure. Enter edits the selected event; Ctrl+P plays.", "已应用乐谱朗读。左/右方向键在书面位置之间移动；上/下方向键选择同时发声的音符或五线谱；Ctrl+Page Up 和 Ctrl+Page Down 按小节移动。按 Enter 编辑所选事件；按 Ctrl+P 播放。" },
            { "Measure ", "小节 " },
            { " selected for reading; the next entry measure is also ", " 已选为阅读；下一个输入小节也是 " },
            { ". Left and Right Arrow move through written positions. Ctrl+E opens note entry.", "。左/右方向键在书面位置之间移动。按 Ctrl+E 打开音符输入。" },
            { "New piano score: 4/4, no sharps or flats, 88 quarter notes per minute, four measures. Use New score to choose parts, time signature and key signature. Ctrl+Shift+T changes time and key in an existing score. Composer commands (Ctrl+K) explains other actions.", "新建钢琴乐谱：4/4，无升降号，每分钟 88 个四分音符，共四小节。请用“新建乐谱”选择声部、拍号与调号。按 Ctrl+Shift+T 更改现有乐谱的拍号与调号。“作曲命令 (Ctrl+K)”介绍其他操作。" },
            { "Apply or discard the current proposal before adding more notes.", "在添加更多音符之前，请先应用或放弃当前提议。" },
            { " note entries added to the score. Applied score reading is focused. Left and Right Arrow move through notes; Ctrl+Page Up and Ctrl+Page Down move by measure. Ctrl+P plays.", " 条音符已添加到乐谱。“已应用乐谱朗读”已聚焦。左/右方向键遍历音符；Ctrl+Page Up 和 Ctrl+Page Down 按小节移动。按 Ctrl+P 播放。" },
            { "Note added to the score. Ctrl+S saves it. Tab from Describe music reaches Applied score reading; Ctrl+P plays.", "音符已添加到乐谱。按 Ctrl+S 保存。从“描述音乐”按 Tab 到达“已应用乐谱朗读”；按 Ctrl+P 播放。" },
            { "Apply or discard the current proposal before entering notes directly.", "在直接输入音符之前，请先应用或放弃当前提议。" },
            { "New score created: ", "已新建乐谱：" },
            { ". Ctrl+Shift+T changes time and key later; Score settings holds tempo and length.", "。按 Ctrl+Shift+T 可稍后更改拍号与调号；“乐谱设置”中有速度与长度。" },
            { "Save score as", "乐谱另存为" },
            { "Replace the existing file?", "替换现有文件吗？" },
            { "Save as", "另存为" },
            { "Saved editable project, description and unfinished entry: ", "已保存可编辑工程、描述与未完成条目：" },
            { "Exported applied music to ", "已将应用的音乐导出到 " },
            { ". The editable project and unfinished entry remain separate.", "。可编辑工程与未完成的条目仍然分开。" },
            { "Returned from the Reader. Your composing project remains open.", "已从读谱器返回。你的作曲工程仍开着。" },
            { "The Composer menu is available when this window is opened from SpeakTab.", "作曲器菜单在从 SpeakTab 打开此窗口时可用。" },
            { "&Save project...", "保存工程...(&S)" },
            { "Save project, shortcut Ctrl+S", "保存工程，快捷键 Ctrl+S" },
            { "Menu keys Alt F, then S. Save the editable composition and unfinished entry. Ctrl+S opens the same command.", "菜单键 Alt+F 然后按 S。保存可编辑的作曲与未完成的条目。按 Ctrl+S 打开同一命令。" },
            { "Save as... (&X)", "另存为... (&X)" },
            { "Save as, shortcut Ctrl+Shift+S", "另存为，快捷键 Ctrl+Shift+S" },
            { "Menu keys Alt F, then X. Choose editable project, MusicXML, Guitar Pro or MIDI in Save as type. Ctrl+Shift+S opens this command.", "菜单键 Alt+F 然后按 X。在“另存为类型”中选择可编辑工程、MusicXML、Guitar Pro 或 MIDI。按 Ctrl+Shift+S 打开此命令。" },
            { "In a score with multiple supplied staves, Up and Down move through every item at the current beat. Left and Right follow the selected item's staff to its previous or next new note. Without a staff choice, Left and Right move through score time. Control Left and Control Right jump by measure. Alt Left and Alt Right go to chord changes.", "在包含多个提供声部的乐谱中，上/下移动遍历当前拍的每个条目。左/右跟随所选条目的五线谱到其上一个或下一个新音符。若未选择声部，左/右按乐谱时间移动。Ctrl+左/右按小节跳转。Alt+左/右到和弦变化处。" },
            { " loaded. Left and Right Arrow follow new notes on the selected item's staff when supplied; otherwise they move through score time. Ctrl+Right jumps to the next measure.", " 已加载。左/右方向键跟随已选条目五线谱上的新音符（若提供）；否则按乐谱时间移动。Ctrl+右方向键跳到下一小节。" },
            { "SpeakTab - Written Claude questions", "SpeakTab - 书面 Claude 问题" },
            { "SpeakTab - Written Gemini questions", "SpeakTab - 书面 Gemini 问题" },
            { "Claude speech silenced. Teacher and microphone unchanged.", "Claude 语音已静音。教师与麦克风不变。" },
            { "Gemini speech silenced. Teacher and microphone unchanged.", "Gemini 语音已静音。教师与麦克风不变。" },
            { "Claude speech resumed. Teacher and microphone unchanged.", "Claude 语音已恢复。教师与麦克风不变。" },
            { "Gemini speech resumed. Teacher and microphone unchanged.", "Gemini 语音已恢复。教师与麦克风不变。" },
            { "Claude speech choice saved.", "Claude 语音选择已保存。" },
            { "Gemini speech choice saved.", "Gemini 语音选择已保存。" },
            { "Claude dictation receives sound. Speak a question, then pause. Stop Claude ends dictation.", "Claude 听写收到声音。请说一个问题，然后停顿。停止 Claude 结束听写。" },
            { "Gemini dictation receives sound. Speak a question, then pause. Stop Gemini ends dictation.", "Gemini 听写收到声音。请说一个问题，然后停顿。停止 Gemini 结束听写。" },
            { "Claude dictation is listening; no sound detected yet. Speak when ready, or choose Stop Claude.", "Claude 听写正在监听；尚未检测到声音。准备好就说话，或选择“停止 Claude”。" },
            { "Gemini dictation is listening; no sound detected yet. Speak when ready, or choose Stop Gemini.", "Gemini 听写正在监听；尚未检测到声音。准备好就说话，或选择“停止 Gemini”。" },
            { "Choose Stop Claude to end it, then Test voice again.", "请选择“停止 Claude”结束它，然后再次测试语音。" },
            { "Choose Stop Gemini to end it, then Test voice again.", "请选择“停止 Gemini”结束它，然后再次测试语音。" },
            { "Choose Stop Claude to cancel.", "请选择“停止 Claude”取消。" },
            { "Choose Stop Gemini to cancel.", "请选择“停止 Gemini”取消。" },
            { "Claude dictation is listening. Say your question and pause; Stop Claude ends dictation.", "Claude 听写正在监听。请说你的问题然后停顿；停止 Claude 结束听写。" },
            { "Gemini dictation is listening. Say your question and pause; Stop Gemini ends dictation.", "Gemini 听写正在监听。请说你的问题然后停顿；停止 Gemini 结束听写。" },
            { "Asking Claude. Please wait.", "正在询问 Claude。请稍候。" },
            { "Asking Gemini. Please wait.", "正在询问 Gemini。请稍候。" },
            { "Speaking the written Claude answer with Windows voice. Stop Claude stops it. Microphone off.", "正在用 Windows 语音朗读 Claude 的书面答案。停止 Claude 可停止朗读。麦克风已关闭。" },
            { "Speaking the written Gemini answer with Windows voice. Stop Gemini stops it. Microphone off.", "正在用 Windows 语音朗读 Gemini 的书面答案。停止 Gemini 可停止朗读。麦克风已关闭。" },
            { "Claude dictation is listening. Pause to send. Stop Claude ends dictation.", "Claude 听写正在监听。停顿即发送。停止 Claude 结束听写。" },
            { "Gemini dictation is listening. Pause to send. Stop Gemini ends dictation.", "Gemini 听写正在监听。停顿即发送。停止 Gemini 结束听写。" },
            { "Restart Claude question dictation after replies: ", "在回复后重新开始 Claude 问题听写：" },
            { "Restart Gemini question dictation after replies: ", "在回复后重新开始 Gemini 问题听写：" },
            { " Start dictation explicitly to begin. Stop Claude ends written question dictation. F9 stops the separate AI teacher. Voice control is separate.", " 要开始，请明确启动听写。停止 Claude 结束书面问题听写。按 F9 停止单独的 AI 教师。语音控制是独立的。" },
            { " Start dictation explicitly to begin. Stop Gemini ends written question dictation. F9 stops the separate AI teacher. Voice control is separate.", " 要开始，请明确启动听写。停止 Gemini 结束书面问题听写。按 F9 停止单独的 AI 教师。语音控制是独立的。" },
            { "AI teacher always uses spoken replies. Speak written answers changes only the separate written question conversation.", "AI 教师始终使用语音回复。“朗读书面答案”只改变单独的书面提问对话。" },
            { "Enter your OpenAI API key in AI teacher API access key to record or speak. Typed questions still work. Claude or Gemini keys and ChatGPT sign-in cannot be used as the voice key.", "请在“AI 教师 API 访问密钥”中输入你的 OpenAI API 密钥以录制或朗读。打字提问仍可用。Claude 或 Gemini 的密钥与 ChatGPT 登录不能用作语音密钥。" },
            { "This question was stopped before an answer arrived.", "这个问题在答案到来之前就被停止了。" },
            { "Stopped. Microphone off. No answer arrived for this question.", "已停止。麦克风已关闭。本问题没有收到答案。" },
            { "Could not answer this question. ", "无法回答这个问题。 " },
            { "Could not finish this question. ", "无法完成这个问题。 " },
            { " Conversation stopped.", " 对话已停止。" },
            { "In-app PDF repair offers a saved ChatGPT account connection or a Claude or Gemini API key. Choose the repair assistant and model before sending. Prepared prompts on the ChatGPT website are a separate route if needed. After a first pass, follow its next steps. In this repair window, F8 focuses your correction message. In the main reader, F8 starts the AI teacher. Editing the initial request below starts a separate repair.", "应用内 PDF 修复可使用已保存的 ChatGPT 账号连接，或 Claude 或 Gemini 的 API 密钥。发送前请先选择修复助手与模型。ChatGPT 网站上的准备好的提示词是另一条可用的路。首轮完成后，请按其后续步骤操作。在此修复窗口中，按 F8 聚焦你的纠正留言。在主读谱器中，按 F8 启动 AI 教师。编辑下方的初始请求会开始一次单独的修复。" },
            { "What should the AI recover or repair? Include a page, part or measure range if needed. Recover all readable music, timing, markings and written instructions.", "AI 应恢复或修复什么内容？如有需要，请注明页码、声部或小节范围。请恢复所有可读的音乐、时值、标记与书面指示。" },
            { "Enter a Google AI Studio API key for this session. The suggested Gemini model is ready; Load models offers others. Gemini website sign-in is separate.", "请输入本次会话的 Google AI Studio API 密钥。建议的 Gemini 模型已就绪；“加载模型”可提供其他模型。Gemini 网站登录是分开的。" },
            { "For an accuracy-first music PDF, GPT-6.1 Sol with High effort is a suggested starting point, not a music-transcription benchmark. Clear chord sheets or straightforward text can start at Medium. Low may suit simple text cleanup; use it cautiously for music. Extra high and Maximum can take longer and use more allowance without guaranteeing more accurate notes. Reserve those settings or a stronger available model for difficult passages. Model default leaves effort to the selected model. Explicit effort choices here are available for GPT-6.1 Sol; other models retain their defaults.\r\n\r\nChatGPT saved connection uses your account's available plan allowance and credits. OpenAI, Claude and Gemini API key modes use their separate provider billing or credits. An API key alone does not improve accuracy. The ChatGPT website uses its own signed-in session; paste the prepared request and attach the original there, then download and open returned music yourself. It can help with an interactive investigation of difficult passages.\r\n\r\nBegin with a short representative passage and review its result before committing a long score to a costly or slow setting. Keep the original and read reported coverage. Higher effort is not proof of correct music. Current prices, limits and model availability depend on the chosen account and provider.", "对于以准确为先的音乐 PDF，建议从 GPT-6.1 Sol 加“高”工作量起步，这不是音乐转录基准。清晰的和弦谱或简单的文本可以从“中”起步。“低”适合简单的文本清理，用于音乐时请谨慎。“超高”与“最大”可能更慢、更耗额度，但不保证音符更准确。请把这些设置或更强的可用模型留给困难的段落。“模型默认”把工作量交给所选模型。这里的显式工作量选项适用于 GPT-6.1 Sol；其他模型保留各自的默认值。\r\n\r\nChatGPT 已保存连接使用你账号的可用套餐额度与积分。OpenAI、Claude 与 Gemini 的 API 密钥模式使用各自提供方的计费或积分。光有 API 密钥并不能提高准确度。ChatGPT 网站使用它自己登录的会话；请在那里粘贴准备好的请求并附上原文件，然后自行下载并打开返回的音乐。它可以帮助对困难段落做交互式排查。\r\n\r\n请先从一段有代表性的短段落开始，检查结果，再把长谱交给昂贵或缓慢的设置。保留原文件并阅读报告的覆盖范围。更高的工作量不是音乐正确的证明。当前价格、限额与模型可用性取决于所选账号与提供方。" },
            { "F6 reads the full report. Tab to {0} and press Space to open the result without sending another request. For your own correction, F8 focuses Message to AI repair; type the concern, then Ctrl+Shift+Enter requests an actual correction. Ctrl+Enter only sends a discussion message. Editing the initial repair request starts a separate repair.", "按 F6 阅读完整报告。按 Tab 到{0}并按空格可打开结果，不会再发送请求。如需自行修正，按 F8 聚焦“给 AI 修复的消息”；输入问题后按 Ctrl+Shift+Enter 请求实际修正。Ctrl+Enter 只发送讨论消息。编辑最初的修复请求会开始一次单独的修复。" },
            { "Waiting for this answer", "正在等待这条回答" },
            { "Ctrl+Shift+H opens Guided tutorials. Choose a lesson with Up or Down, then Tab to its text. Previous step and Next step move within the lesson; Show whole lesson displays every step. Checked practice is optional. Choose Read whole practice lesson there to read all its steps without checking your work. Alt+Tab returns to SpeakTab to try an action.", "按 Ctrl+Shift+H 打开引导教程。用上/下方向键选择一课，然后按 Tab 到其文本。“上一步”和“下一步”在课内移动；“显示整课”显示全部步骤。检查练习是可选的。在那里选择“读整课练习”可不经检查读完其全部步骤。按 Alt+Tab 回到 SpeakTab 尝试操作。" },
            { "For one note, choose its letter, accidental and octave, then press Enter. You do not need Add this pitch to chord. For a chord, use Add this pitch to chord for each note that should sound together, then Enter once for the complete chord.", "对于一个音符，请选择其字母、变音记号与八度，然后按 Enter。不需要“将此音高加入和弦”。对于和弦，请对每个应同时发声的音符使用“将此音高加入和弦”，然后按一次 Enter 完成整个和弦。" },
            { "Choose Pitch letter and Pitch octave, then Duration; Enter adds that note. For a chord, choose each pitch and use Add selected pitch to chord (Ctrl+Alt+A); Enter adds them together. Ctrl+Alt+Z removes the last score entry from either route. Or press Ctrl+E to type C4 quarter or C4+G3 whole in Piano note or chord. F11 reports where you are and what Enter will do. Ctrl+M focuses Measure, Ctrl+Alt+B focuses Beat, Ctrl+Alt+U focuses Duration, Ctrl+Alt+D focuses Dynamic, Ctrl+Alt+W focuses Written direction, and Ctrl+Alt+G focuses music already added.", "请选择音高字母与音高八度，然后选择时值；按 Enter 添加该音符。对于和弦，请逐个选择音高并使用“将所选音高加入和弦”（Ctrl+Alt+A）；按 Enter 一起添加。Ctrl+Alt+Z 可从任一路删除最后一个乐谱条目。或按 Ctrl+E 在“钢琴音符或和弦”中输入 C4 quarter 或 C4+G3 whole。按 F11 报告你所在的位置与按 Enter 会做什么。Ctrl+M 聚焦小节，Ctrl+Alt+B 聚焦拍，Ctrl+Alt+U 聚焦时值，Ctrl+Alt+D 聚焦力度，Ctrl+Alt+W 聚焦书面指示，Ctrl+Alt+G 聚焦已添加的音乐。" },
            { "Add selected pitch to chord", "将所选音高加入和弦" },
            { "Piano note or chord", "钢琴音符或和弦" },
            { "Chord notes — optional; all play together", "和弦音符（可选；全部同时演奏）" },
            { "Remove last entered note", "删除最后输入的音符" },
            { "Add to chord", "加入和弦" },
            { "Position chosen. ", "已选择位置。 " },
            { "Applied score reading. Left and Right Arrow move between written positions; Up and Down Arrow choose simultaneous notes or staves; Ctrl+Page Up and Ctrl+Page Down move by measure. Ctrl+E returns to note selection. Enter here does not add a note.", "已应用乐谱朗读。左/右方向键在书面位置之间移动；上/下方向键选择同时发声的音符或五线谱；Ctrl+Page Up 和 Ctrl+Page Down 按小节移动。按 Ctrl+E 回到音符选择。在此按 Enter 不会添加音符。" },
            { "Applied score reading focused. Left and Right Arrow move between written positions; Ctrl+Page Up and Ctrl+Page Down move by measure. Ctrl+E returns to note selection.", "已聚焦已应用乐谱朗读。左/右方向键在书面位置之间移动；Ctrl+Page Up 和 Ctrl+Page Down 按小节移动。按 Ctrl+E 回到音符选择。" },
            { "No applied note at this position. Ctrl+E returns to note selection.", "此位置没有已应用的音符。按 Ctrl+E 回到音符选择。" },
            { ". Ctrl+E returns to note selection; Enter here does not add a note.", "。按 Ctrl+E 回到音符选择；在此按 Enter 不会添加音符。" },
            { "No ChatGPT conversation is open. Enter notes directly, or choose Interpret with ChatGPT to start one.", "没有打开的 ChatGPT 对话。请直接输入音符，或选择“用 ChatGPT 解释”开始一个对话。" },
            { "No ChatGPT question is waiting. Describe a new request and choose Interpret with ChatGPT.", "没有等待的 ChatGPT 问题。请描述新请求并选择“用 ChatGPT 解释”。" },
            { "Up and Down move through every row at the current beat. Left and Right follow the selected staff when one is selected; otherwise they move through all beats. Ctrl Left and Right jump by measure. Tab reads the full explanation.", "上/下移动遍历当前拍的每一行。左/右跟随已选的五线谱（若已选）；否则遍历所有拍。Ctrl+左/右按小节跳转。按 Tab 阅读完整说明。" },
            { "Score notes by beat. Up and Down: every row at this beat. Left and Right: new notes on the selected staff when available.", "按拍分的乐谱音符。上/下：本拍的每一行。左/右：已选五线谱上的新音符（若有）。" },
            { "Left and Right follow the selected staff to its next or previous new note when available; otherwise they move through score time. Ctrl Left and Right jump by measure. Tab reads the full explanation.", "左/右跟随已选五线谱到其下一个或上一个新音符（若有）；否则遍历乐谱时间。Ctrl+左/右按小节跳转。按 Tab 阅读完整说明。" },
            { "Notes at this beat. Up/Down: notes; Left/Right: selected staff when available.", "本拍的音符。上/下：音符；左/右：已选五线谱（若有）。" },
            { "Strings at this beat. Up/Down: strings; Left/Right: selected staff when available.", "本拍的弦。上/下：弦；左/右：已选五线谱（若有）。" },
            { "Load Claude models", "加载 Claude 模型" },
            { "Load Gemini models", "加载 Gemini 模型" },
            { "Google AI Studio API key for Gemini, this session only", "本会话专用的 Google AI Studio API 密钥（Gemini）" },
            { "Claude Console API key for written questions, this session only", "本会话专用的 Claude Console API 密钥（书面提问）" },
            { "Enter the selected provider's API key. Website subscriptions are separate. The key is cleared when this chat closes.", "请输入所选服务的 API 密钥。网站订阅是分开的。关闭此次对话时密钥会被清除。" },
            { "Claude answer model", "Claude 答案模型" },
            { "Gemini answer model", "Gemini 答案模型" },
            { "Written Claude questions and AI teacher", "书面 Claude 问题与 AI 教师" },
            { "Written Gemini questions and AI teacher", "书面 Gemini 问题与 AI 教师" },
            { "Written Claude questions", "书面 Claude 问题" },
            { "Written Gemini questions", "书面 Gemini 问题" },
            { "Silence Claude speech", "静音 Claude 语音" },
            { "Resume Claude speech", "恢复 Claude 语音" },
            { "Silence Gemini speech", "静音 Gemini 语音" },
            { "Resume Gemini speech", "恢复 Gemini 语音" },
            { "Claude uses a separate Console API key. Enter it for this session, then choose Load Claude models. Claude website sign-in does not connect this app.", "Claude 需单独的 Console API 密钥。请为本次会话输入密钥，然后选择“加载 Claude 模型”。Claude 网站登录不会连接此应用。" },
            { "Gemini uses a Google AI Studio API key for this session. Enter it, then ask or choose Load Gemini models. Gemini website sign-in does not connect this app.", "Gemini 需 Google AI Studio API 密钥。请为本次会话输入密钥，然后提问或选择“加载 Gemini 模型”。Gemini 网站登录不会连接此应用。" },
            { "ChatGPT account connected. Choose Refresh ChatGPT models.", "ChatGPT 账号已连接。请选择“刷新 ChatGPT 模型”。" },
            { "ChatGPT is not connected. Press F4 to connect for questions and repair.", "ChatGPT 未连接。请按 F4 连接，以便提问与修复。" },
            { "Enter a Google AI Studio API key, then choose Load Gemini models.", "请输入 Google AI Studio API 密钥，然后选择“加载 Gemini 模型”。" },
            { "Enter a Claude Console API key, then choose Load Claude models.", "请输入 Claude Console API 密钥，然后选择“加载 Claude 模型”。" },
            { "Loading Claude models…", "正在加载 Claude 模型..." },
            { "Loading Gemini models…", "正在加载 Gemini 模型..." },
            { " API key accepted for this session. Choose a model and ask a question.", " API 密钥已接受，可在本会话中使用。请选择模型并提问。" },
            { " returned no available models for this key.", " 此密钥未返回可用模型。" },
            { "Selected provider API key for written questions, this session only", "本会话所选服务书面提问的 API 密钥" },
            { "Enter a Claude Console or Google AI Studio API key for the selected service. Press Enter to load models. Website subscriptions are separate. The key is cleared when this chat closes.", "请输入所选服务的 Claude Console 或 Google AI Studio API 密钥。按 Enter 加载模型。网站订阅是分开的。关闭此次对话时密钥会被清除。" },
            { "Describe what seems wrong in Message to AI repair (F8), then choose this correction action.", "请在“给 AI 修复的留言（F8）”中描述哪里不对，然后选择此纠正操作。" },
            { "\r\n\r\nIn-app PDF repair offers a saved ChatGPT account connection or a Claude or Gemini API key. Choose the repair assistant and model before sending. Prepared prompts on the ChatGPT website are a separate route you can use if needed.", "\r\n\r\n应用内 PDF 修复可使用已保存的 ChatGPT 账号连接，或 Claude 或 Gemini 的 API 密钥。发送前请先选择修复助手与模型。ChatGPT 网站上的准备好的提示词是另一条可用的路。" },
            { "\r\n\r\nThe repair aims to recover the full written music as MusicXML. It checks the actual parts, rhythm and markings, and reports details it cannot read. Keep the original PDF and compare each part of the result with it.\r\n\r\nIf you already have a converted score, close these PDF choices and open the score directly in the Reader with Ctrl+O. Compare it with the original PDF. Conversion may miss notes, timing or instructions; opening or playing a file does not establish musical accuracy. Local recognition is not run automatically.", "\r\n\r\n修复旨在将完整书面音乐恢复为 MusicXML。它检查实际声部、节奏与标记，并报告无法读取的详情。请保留原 PDF，并将结果的每个声部与它对照。\r\n\r\n如果你已有转换好的乐谱，请关闭这些 PDF 选择，直接在读谱器中用 Ctrl+O 打开乐谱。请将其与原 PDF 对照。转换可能漏掉音符、时值或指示；打开或播放文件不能证明音乐准确性。本地识别不会自动运行。" },
            { "Written ChatGPT connection: ", "书面 ChatGPT 连接：" },
            { "Written ChatGPT is not connected. Press F4 to connect for questions and repair.", "书面 ChatGPT 未连接。请按 F4 连接以提问与修复。" },
            { "Written ChatGPT questions and AI teacher", "书面 ChatGPT 问题与 AI 教师" },
            { "Written ChatGPT: ", "书面 ChatGPT：" },
            { ". The full saved text remains available above.", "。完整已保存文本仍在上方可用。" },
            { "AI conversation and reading stopped.", "AI 对话与朗读已停止。" },
            { "AI conversation stopped. Reading saved notes.", "AI 对话已停止。正在朗读已保存的笔记。" },
            { "Finished reading saved notes. AI remains off. Start the teacher again when needed.", "已读完保存的笔记。AI 仍关闭。需要时请重新启动教师。" },
            { "Practice note audio status", "练习笔记音频状态" },
            { "Read notes uses Windows voice and stops the AI conversation. Stop audio ends reading aloud; F9 stops both. Escape closes this window.", "“朗读笔记”使用 Windows 语音并停止 AI 对话。“停止音频”结束朗读；按 F9 停止两者。按 Esc 关闭此窗口。" },
            { "Reading stopped.", "朗读已停止。" },
            { "Saved practice notes", "已保存的练习笔记" },
            { "Saved practice notes with passage locations", "带段落位置的已保存练习笔记" },
            { "Windows speech could not read the notes: ", "Windows 语音无法朗读笔记：" },
            { "Beat attributes", "拍属性" },
            { "Compact string-fret explanation", "简明弦品说明" },
            { "Concise explanation of current notes", "当前音符的简明说明" },
            { "Edit playback tuning", "编辑播放调弦" },
            { "Reader status", "读谱器状态" },
            { "SpeakTab - Tuning", "SpeakTab - 调弦" },
            { "Tuning and source availability", "调弦与来源可用性" },
            { "Tuning entry guidance and validation", "调弦输入指导与验证" },
            { "Use entered tuning", "使用输入的调弦" },
            { "Use entered tuning note", "使用输入的调弦音符" },
            { "User-provided tuning (high to low):", "用户提供的调弦（从高到低）：" },
            { "User-provided tuning, high to low", "用户提供的调弦，从高到低" },
            { "AI music teacher setup", "AI 音乐教师设置" },
            { "AI teacher setup steps", "AI 教师设置步骤" },
            { "Automatically remember lesson conversation for each piece locally", "自动在本地记住每首曲子的课程对话" },
            { "One teacher, separate guitar and piano preferences. These local preferences are sent as context when you use AI teaching. Leave any answer blank or change it later.", "一位教师，吉他与钢琴偏好分开设置。这些本地偏好在使用 AI 教学时作为上下文发送。任何答案均可留空或日后更改。" },
            { "Spoken onboarding has not started", "语音引导尚未开始" },
            { "Starting spoken onboarding. Checking the live teacher connection.", "正在开始语音引导。正在检查实时教师连接。" },
            { "Teacher profile and onboarding", "教师档案与引导" },
            { "Teacher profile saved.", "教师档案已保存。" },
            { "Copy the actual tab or chord text from the page. If the page contains only the music, Ctrl+A selects it; then press Ctrl+C. On a mixed page, select only the music text and press Ctrl+C. Return here, choose Paste clipboard (Alt+A), then Tab to Import text and press Space. Text inside a picture cannot be copied this way.", "请从页面复制实际的谱或和弦文本。如果页面只有音乐，请按 Ctrl+A 全选，然后按 Ctrl+C。在混合页面上，请只选择音乐文本并按 Ctrl+C。返回此处，选择“粘贴剪贴板”（Alt+A），然后按 Tab 到“导入文本”并按空格。图片中的文本无法这样复制。" },
            { "Import text", "导入文本" },
            { "Paste and import status", "粘贴与导入状态" },
            { "Paste tab or chord text from a page", "从页面粘贴谱或和弦文本" },
            { "Paste the actual tab or chord chart text here", "请在此粘贴实际的谱或和弦谱文本" },
            { "Paste the music text, then Tab to Import text and press Space.", "请粘贴音乐文本，然后按 Tab 到“导入文本”并按空格。" },
            { "Tab or chord text found. Tab to Import text and press Space.", "已找到谱或和弦文本。请按 Tab 到“导入文本”并按空格。" },
            { "This looks like an API key. Do not paste keys into a music import box.", "这看起来像 API 密钥。请勿将密钥粘贴到音乐导入框中。" },
            { ".", "。" },
            { "Choose a part with Up or Down Arrow, then press Enter to read it.", "请用上/下方向键选择声部，然后按 Enter 阅读。" },
            { "Could not list the score's readable parts. ", "无法列出乐谱的可读声部。" },
            { "Could not read that musical part. ", "无法读取该乐谱声部。" },
            { "Current musical part kept: ", "当前乐谱声部保持不变：" },
            { "Finding musical parts in ", "正在查找乐谱声部，来自 " },
            { "Musical part", "乐谱声部" },
            { "Opening cancelled. Choose a part when you reopen the score.", "打开已取消。重新打开乐谱时请选择声部。" },
            { "Play the checked parts from the current position. All parts are checked the first time.", "从当前位置播放已勾选的声部。首次全部勾选。" },
            { "Please wait for the current score to finish loading before choosing a musical part.", "请等待当前乐谱加载完成，再选择乐谱声部。" },
            { "Reading the chosen musical part. Please wait.", "正在读取所选乐谱声部。请稍候。" },
            { " percent. A new speed plan starts at Starting speed. Turning increases off keeps the current speed. At target the loop keeps repeating at that speed.", " %。新的速度计划从起始速度开始。关闭增速会保持当前速度。到达目标后循环以该速度继续重复。" },
            { "Choose the range and optional speed increases here. Cancel keeps both unchanged.", "请在此选择范围与可选增速。按“取消”保持两者不变。" },
            { "Current loop state and endpoints", "当前循环状态与端点" },
            { "Current playback speed: ", "当前播放速度：" },
            { "Keep exact current loop endpoints, including partial beats", "保持当前循环端点不变，包括不完整拍" },
            { "Loop measures", "循环小节" },
            { "Loop measures and automatic speed increases", "循环小节与自动增速" },
            { "Target speed must be at least starting speed.", "目标速度必须至少为起始速度。" },
            { "Voice control on/off", "语音控制开/关" },
            { "Voice control window", "语音控制窗口" },
            { "Drum playback status", "鼓播放状态" },
            { "Drum rhythm", "鼓节奏" },
            { "Drum tempo in BPM", "鼓速度（BPM）" },
            { "Drum volume percent", "鼓音量百分比" },
            { "Drums could not start: ", "鼓无法启动：" },
            { "Practice drums", "练习鼓" },
            { "Quarter-note BPM except 6/8, which uses dotted quarters.", "四分音符 BPM，6/8 除外（6/8 使用附点四分音符）。" },
            { "Tempo, BPM", "速度，BPM" },
            { "Volume, percent", "音量，百分比" },
            { "Could not play the checked parts. ", "无法播放已勾选的声部。" },
            { "Export checked parts", "导出已勾选的声部" },
            { "MIDI parts", "MIDI 声部" },
            { "Open an original MusicXML, MuseScore or Guitar Pro score with several parts to choose a mix.", "请打开一份有多声部的原 MusicXML、MuseScore 或 Guitar Pro 乐谱以选择混音。" },
            { "Parts to export", "要导出的声部" },
            { "Parts to hear", "要听的声部" },
            { "Play checked parts", "播放已勾选的声部" },
            { "Preparing the checked parts. Escape cancels.", "正在准备已勾选的声部。按 Esc 取消。" },
            { "Speed percent", "速度百分比" },
            { "Use Up and Down to choose a part. Press Space to check or uncheck it.", "请用上/下选择声部。按空格勾选或取消勾选。" },
            { " English braille locally.", "英文盲文（本地）。" },
            { "Open a reading before exporting textual braille.", "请先打开读谱，再导出文本盲文。" },
            { "Textual BRF exported: ", "文本 BRF 已导出：" },
            { "Textual braille export failed: ", "文本盲文导出失败：" },
            { "Translating the prose reading to ", "正在将散文读谱翻译为 " },
            { ".\r\n\r\nFor ten minutes this window checks for new Guitar Pro downloads. One stable new file is imported automatically; if several arrive, select the intended file. Existing downloads are ignored; Choose downloaded file can open one already saved or saved elsewhere. Import checks structure, not musical accuracy. Sign-in and website export remain browser actions. Closing this window stops waiting.\r\n\r\nPage: ", "。\r\n\r\n此窗口会在十分钟内检查新的 Guitar Pro 下载。一个稳定的新文件会自动导入；如果到达多个，请选择目标文件。已有下载会被忽略；“选择已下载文件”可以打开已保存或保存在别处的文件。导入只检查结构，不检查音乐准确性。登录与网站导出仍是浏览器操作。关闭此窗口会停止等待。\r\n\r\n页面：" },
            { "Browser download instructions and import status", "浏览器下载说明与导入状态" },
            { "Choose downloaded file", "选择已下载文件" },
            { "Choose your downloaded Guitar Pro file", "选择你下载的 Guitar Pro 文件" },
            { "Import selected download", "导入所选下载" },
            { "New downloaded Guitar Pro files", "新下载的 Guitar Pro 文件" },
            { "Stop waiting and return to music", "停止等待并返回音乐" },
            { "Ultimate Guitar: sign in, download and import", "Ultimate Guitar：登录、下载与导入" },
            { "Use Alt+Tab to reach your normal browser. Sign in to Ultimate Guitar there, open a Guitar Pro arrangement, and use the site's Export/download control when available. Save the Guitar Pro file into ", "请用 Alt+Tab 切换到你的常用浏览器。在那里登录 Ultimate Guitar，打开一份 Guitar Pro 编排，并在可用时使用网站的导出/下载控件。请将 Guitar Pro 文件保存到 " },
            { "Export music files", "导出音乐文件" },
            { "Import tab from web address", "从网址导入谱" },
            { "Choose the letter printed on your standard 10-hole Richter diatonic harmonica. This is the instrument key, not necessarily the song key.", "请选择标准 10 孔 Richter 全音阶口琴上印的字母。这是乐器调，不是歌曲调。" },
            { "Enter a line such as +4 -4 4 -4 | +5 r -5. The original text is preserved in the reading.", "请输入一行，如 +4 -4 4 -4 | +5 r -5。原文保留在读谱中。" },
            { "Harmonica tab instructions", "口琴谱说明" },
            { "Import and read", "导入并阅读" },
            { "Key printed on harmonica:", "口琴上印的调：" },
            { "Key printed on the harmonica", "口琴上印的调" },
            { "Paste harmonica hole-number tablature", "粘贴口琴孔号谱" },
            { "Read harmonica tab", "读取口琴谱" },
            { "Read tab text — choose harmonica key", "读取谱文本——选择口琴调" },
            { "Standard 10-hole Richter tuning. +4 or 4 means hole 4 blow; -4 means hole 4 draw. Use spaces between symbols, | for a barline and r for a rest. A supported bend uses apostrophe or b, such as -4'. Each symbol gets one inferred practice beat because plain tab does not specify exact rhythm. Unsupported symbols remain in the source and are announced without guessed notes.", "标准 10 孔 Richter 调弦。+4 或 4 表示第 4 孔吹；-4 表示第 4 孔吸。请用空格分隔符号，用 | 表示小节线，用 r 表示休止。支持的弯音使用撇号或 b，如 -4'。每个符号获得一个推断的练习拍，因为纯文本谱不指定确切节奏。不支持的符号保留在来源中，并播报而不猜测音符。" },
            { "AI teacher microphone", "AI 教师麦克风" },
            { "AI teacher setup status", "AI 教师设置状态" },
            { "AI teacher speech speed", "AI 教师语速" },
            { "AI teacher voice", "AI 教师语音" },
            { "Enter the AI teacher key, or uncheck Remember before saving.", "请输入 AI 教师密钥，或在保存前取消勾选“记住”。" },
            { "Remember AI teacher API access key", "记住 AI 教师 API 访问密钥" },
            { "Set the AI teacher API key, whether to remember it, voice, microphone and speech speed. Save applies the choices; Cancel keeps the earlier setup.", "请设置 AI 教师 API 密钥、是否记住它、语音、麦克风与语速。“保存”应用所选内容；“取消”保留先前设置。" },
            { "Choose a written picking or strumming pattern, or a fret-tab position. Chord names alone are not a pattern.", "请选择书面拨弦或扫弦模式，或品谱位置。仅和弦名不是模式。" },
            { "Close written patterns", "关闭书面模式" },
            { "No explicit bass/string picking instruction, written stroke, count-and-D/U pattern or six-line fret tab was found in this source. A chord chart is not a pattern. For a copied webpage, save/copy the lesson's pattern as well as its chord chart. Images and video-only patterns are not read by this text-pattern view.", "在此来源中未找到明确的低音/弦拨弦指示、书面扫弦、数拍与 D/U 模式或六线品谱。和弦谱不是模式。对于复制的网页，请同时保存/复制课程的模式与其和弦谱。图片与纯视频模式不由此文本模式视图读取。" },
            { "Written guitar patterns", "书面吉他模式" },
            { "Written pattern explanation", "书面模式说明" },
            { "Written patterns and picked tab positions", "书面模式与拨弦谱位置" },
            { " Written rhythm and rests are used when available. Supported barline repeats and numbered endings play as written. Other jumps and expressive techniques may be approximate.", " 有书面节奏与休止符时使用它们。支持的小节线反复与数字结尾按谱面播放。其他跳跃与表现技法可能为近似。" },
            { "Instrument sound for this reading", "此读谱的乐器音色" },
            { "Playback speed percent", "播放速度百分比" },
            { "Practice beats per minute", "练习每分钟拍数" },
            { "Written practice and effective tempo", "书面练习与实际速度" },
            { " practice-note positions imported. Music unchanged.", " 个练习笔记位置已导入。音乐未更改。" },
            { "Import practice notes", "导入练习笔记" },
            { "Practice notes to import", "要导入的练习笔记" },
            { "Review Markdown practice notes", "检查 Markdown 练习笔记" },
            { "The matching original score and part must be open. Markdown brings practice notes to that score; it does not replace the score file. Import adds comments only. Existing notes, music and bookmarks are kept.\r\n\r\n", "匹配的原乐谱与声部必须打开。Markdown 将练习笔记带到该乐谱；它不替换乐谱文件。导入仅添加注释。已有笔记、音乐与书签均保留。\r\n\r\n" },
            { "The reading changed; import cancelled.", "读谱已更改；导入已取消。" },
            { "Written continuation; practice comment follows.", "书面续写；练习注释随后。" },
            { "\r\nMusicXML file: ", "\r\nMusicXML 文件：" },
            { ". The recovered MusicXML master is retained.", "。已恢复的 MusicXML 主文件已保留。" },
            { "Could not save the selected format: ", "无法以所选格式保存：" },
            { "No recovered MusicXML master is ready yet. Finish the repair or rebuild the saved reading first.", "尚无已恢复的 MusicXML 主文件就绪。请先完成修复或重建已保存的读谱。" },
            { "Saved format from the current recovered music. No AI request was sent.\r\n", "以当前已恢复音乐保存的格式。未发送 AI 请求。\r\n" },
            { "Wait for the current repair or conversation to finish before saving another format.", "请等待当前修复或对话完成，再保存另一格式。" },
            { "\r\nLast saved: ", "\r\n上次保存：" },
            { "Choose the music you want to continue or rebuild.", "请选择要继续或重建的音乐。" },
            { "Continue saved PDF repair", "继续已保存的 PDF 修复" },
            { "Open saved repair", "打开已保存的修复" },
            { "Saved PDF repairs by music filename", "按音乐文件名保存的 PDF 修复" },
            { "Saved repair progress and next passage", "已保存的修复进度与下一段落" },
            { ".\r\nUpdates appear after Eden publishes a newer stable GitHub release with the complete tester ZIP and its SHA256 digest.", "。\r\n当 Eden 发布包含完整测试 ZIP 及其 SHA256 摘要的更新稳定 GitHub 版本后，会出现更新。" },
            { "Available musical parts", "可用的乐谱声部" },
            { "Choose musical part", "选择乐谱声部" },
            { "Choose musical part - ", "选择乐谱声部 - " },
            { "Explanation of selected musical part", "所选乐谱声部的说明" },
            { "This score has no supplied note, rest or marking events in its instrument parts.", "此乐谱的乐器声部中没有提供的音符、休止符或标记事件。" },
            { " No music was saved. Try another query or reconnect ChatGPT if needed.", " 没有保存音乐。请尝试另一查询，或在需要时重新连接 ChatGPT。" },
            { " candidate pages. Checking actual music before listing them…", " 个候选页面。正在列出前检查实际音乐..." },
            { "AI found ", "AI 找到 " },
            { "Normal search found no usable result and automatic AI search could not complete: ", "普通搜索未找到可用结果，自动 AI 搜索也无法完成：" },
            { "Normal search found no usable result. Searching with your connected AI automatically, then checking the actual music…", "普通搜索未找到可用结果。正在用你连接的 AI 自动搜索，然后检查实际音乐..." },
            { "Search ended before an importable result was confirmed. No music was saved; this does not mean the song is unavailable.", "搜索在确认可导入结果前结束。未保存音乐；这并不意味着该歌曲不可用。" },
            { ". Exported all applied parts.", "。已导出全部已应用的声部。" },
            { "Could not export MIDI. ", "无法导出 MIDI。" },
            { "Exporting MIDI.", "正在导出 MIDI。" },
            { "Exporting all applied parts as MIDI.", "正在将全部已应用的声部导出为 MIDI。" },
            { "MIDI saved to ", "MIDI 已保存到 " },
            { "Open a reading and choose the musical part to export.", "请打开读谱并选择要导出的乐谱声部。" },
            { "Braille music panel", "盲文音乐面板" },
            { "Choose a part for the opened score - ", "为打开的乐谱选择声部 - " },
            { "Musical parts in the score", "乐谱中的声部" },
            { "This file needs help", "此文件需要帮助" },
            { "What could not be read and available choices", "无法读取的内容与可用选择" },
            { "Return to app", "返回应用" },
            { "Set up AI and natural voice", "设置 AI 与自然语音" },
            { "Step by step AI key setup", "AI 密钥分步设置" },
            { "VOICE CONTROL WITHOUT AN AI ACCOUNT\r\nCtrl+Alt+L toggles local Voice control. Voice control > Voice control window shows its listening status. Speak a supported reader command, such as next measure or stop music. It uses Windows English speech recognition and microphone permission. It needs no AI account.", "无需 AI 账户的语音控制\r\n按 Ctrl+Alt+L 切换本地语音控制。“语音控制 > 语音控制窗口”显示其监听状态。请说出支持的读谱命令，如 next measure 或 stop music。它使用 Windows 英语语音识别与麦克风权限。不需要 AI 账户。" },
            { "Optional AI repair may help. It sends a separate copy to the provider you choose; ", "可选 AI 修复可能有帮助。它会将一份单独副本发送给你选择的提供方；" },
            { "the original is preserved. If something sounds or seems wrong, try available AI help or work with a musician or someone who can help correct it.", "原件已保留。如果听起来或看起来不对，请尝试可用的 AI 帮助，或与音乐家或能帮助纠正的人一起处理。" },
            { "\r\nCould not inspect Downloads: ", "\r\n无法检查下载文件夹：" },
            { " Choose downloaded file instead.", " 请改用“选择已下载文件”。" },
            { "\r\nImport failed: ", "\r\n导入失败：" },
            { "Both measure numbers must exist in this reading. The loop was not changed.", "两个小节编号都必须存在于此读谱中。循环未更改。" },
            { "Both measure numbers must exist in this reading. Settings unchanged.", "两个小节编号都必须存在于此读谱中。设置未更改。" },
            { " Requested text is incomplete or uncertain: ", " 请求的文本不完整或不确定：" },
            { "the missing range was not identified.", "未识别缺失范围。" },
            { "Type the tuning you know, or choose Close to leave it unchanged.", "请输入你知道的调弦，或选择“关闭”保持不变。" },
            { "Keep the tuning on one line within 120 characters.", "请将调弦保持在一行内，不超过 120 个字符。" },
            { "For text-tab playback, enter Standard, Drop D, DADGAD, half step down, or exactly six string notes high to low, such as E B G D A E. No tuning was changed.", "对于文本谱播放，请输入 Standard、Drop D、DADGAD、降半音，或正好六个弦音（从高到低），如 E B G D A E。调弦未更改。" },
            { "Could not read all six string notes. Use names such as F#3 or Bb2, with optional octaves, in high-to-low order. No tuning was changed.", "无法读取全部六个弦音。请使用 F#3 或 Bb2 之类的名称（可带八度），按从高到低的顺序。调弦未更改。" },
            { "\r\n\r\nYou can repair a PDF with ChatGPT inside SpeakTab. If it takes too long, use SpeakTab's prepared prompts on the ChatGPT website; that may be quicker. ChatGPT is the AI repair step.\r\n\r\nThe repair aims to recover the full written music as MusicXML. It checks the actual parts, rhythm and markings, and reports details it cannot read. Keep the original PDF and compare each part of the result with it.\r\n\r\nIf you already have a converted score, close these PDF choices and open the score directly in the Reader with Ctrl+O. Compare it with the original PDF. Conversion may miss notes, timing or instructions; opening or playing a file does not establish musical accuracy. Local recognition is not run automatically.", "\r\n\r\n你可以在 SpeakTab 内用 ChatGPT 修复 PDF。如果太慢，可以用 ChatGPT 网站上 SpeakTab 准备好的提示，那可能更快。ChatGPT 是 AI 修复步骤。\r\n\r\n修复旨在将完整书面音乐恢复为 MusicXML。它检查实际声部、节奏与标记，并报告无法读取的详情。请保留原 PDF，并将结果的每个声部与它对照。\r\n\r\n如果你已有转换好的乐谱，请关闭这些 PDF 选择，直接在读谱器中用 Ctrl+O 打开乐谱。请将其与原 PDF 对照。转换可能漏掉音符、时值或指示；打开或播放文件不能证明音乐准确性。本地识别不会自动运行。" },
            { " Left and Right continue through the entire score, including the next measure. Notes supplied here at this time are simultaneous. Ctrl Left and Right jump by measure. Tab reads the full explanation.", " 左右方向键可继续遍历整首乐谱，包括下一小节。此处同时提供的音符是同时发声的。Ctrl+左/右方向键按小节跳转。按 Tab 阅读完整说明。" },
            { "Left and Right move through beats across measures. Up and Down select simultaneous notes at the current beat. Ctrl Left and Right jump by measure. Tab reads the full explanation.", "左右方向键可跨小节移动拍。上/下选择当前拍同时发声的音符。Ctrl+左/右方向键按小节跳转。按 Tab 阅读完整说明。" },
            { "Score notes by beat. Up and Down: simultaneous notes; Left and Right: beats.", "按拍排列的乐谱音符。上/下：同时发声的音符；左/右：拍。" },
            { "Up and Down read simultaneous score notes at this time. ", "上/下读取此时同时发声的乐谱音符。" },
            { "Up and Down read strings at this same time. ", "上/下读取此时同一时间的弦。" },
            { "Up and Down read simultaneous score notes at this time. Left and Right follow the selected staff to its next or previous new note when available; otherwise they move through score time. Ctrl Left and Right jump by measure. Tab reads the full explanation.", "上/下读取此时同时发声的乐谱音符。左/右跟随已选五线谱到其下一个或上一个新音符（若有）；否则遍历乐谱时间。Ctrl+左/右按小节跳转。按 Tab 阅读完整说明。" },
            { "Up and Down read strings at this same time. Left and Right follow the selected staff to its next or previous new note when available; otherwise they move through score time. Ctrl Left and Right jump by measure. Tab reads the full explanation.", "上/下读取此时同一时间的弦。左/右跟随已选五线谱到其下一个或上一个新音符（若有）；否则遍历乐谱时间。Ctrl+左/右按小节跳转。按 Tab 阅读完整说明。" },
            { "Checking alternate online song source. Current song remains open.", "正在检查备用在线歌曲来源。当前歌曲保持打开。" },
            { "Creating a corrected copy from your conversation. You can continue talking; F9 cancels. Original preserved.", "正在根据你的对话创建修正副本。你可以继续说话；按 F9 取消。原件已保留。" },
            { "Reading alternate lesson source. Your current song remains open.", "正在读取备用课程来源。当前歌曲保持打开。" },
            { "Original page", "原页" },
            { "PDF reading choices", "PDF 阅读选择" },
            { "PDF workflow guidance", "PDF 工作流程指导" },
            { "Read or repair PDF with ChatGPT", "用 ChatGPT 阅读或修复 PDF" },
            { "Choose one of the 20 checked exercises with Up or Down, then Tab to read its step. Tab to Open this step’s task and press Space. Return here with Alt+Tab, then use Check this step and continue.", "请用上/下选择 20 个检查练习之一，然后按 Tab 阅读其步骤。按 Tab 到“打开本步任务”并按空格。用 Alt+Tab 返回此处，然后使用“检查本步并继续”。" },
            { "Practice lesson", "练习课程" },
            { "SpeakTab checked practice exercises", "SpeakTab 检查练习" },
            { "Measure chords and lyrics", "小节和弦与歌词" },
            { "Printed chords and supplied lyrics for the selected measure", "所选小节的印刷和弦与提供的歌词" },
            { "Read these notes. Escape or Close returns to the score. File, PDF and score repair, Review repair notes opens them again.", "请阅读这些笔记。按 Esc 或“关闭”返回乐谱。文件、PDF 与乐谱修复中的“检查修复笔记”可再次打开它们。" },
            { "Repair notes", "修复笔记" },
            { "Review repair notes", "检查修复笔记" },
            { "\r\nGuitar Pro copy: ", "\r\nGuitar Pro 副本：" },
            { "\r\nMusicXML master: ", "\r\nMusicXML 主文件：" },
            { "\r\nSave project (Ctrl+S) keeps the editable working copy and unfinished work. Only applied music was exported.", "\r\n“保存工程（Ctrl+S）”保留可编辑工作副本与未完成工作。仅导出了已应用的音乐。" },
            { "\r\nThe editable project and unfinished entry remain separate.", "\r\n可编辑工程与未完成的条目仍然分开。" },
            { "This beat length cannot be written with supported notes.", "此拍长度无法用支持的音符写出。" },
            { "Use one named duration for a bend, slide or trill instruction; tied numeric splits need separate explicit notes.", "对于弯音、滑音或颤音指示，请使用一个命名时值；延音线连接的数字拆分需要单独的明确音符。" },
            { "No readable score/document XML was found in this file.", "此文件中未找到可读的乐谱/文档 XML。" },
            { "\r\n\r\nNo file was saved. This result is marked as failed. You can select another result, ask AI for different links, or open the source page. If the browser shows selectable notation, copy it and use Paste copied tab in the reader.", "\r\n\r\n未保存文件。此结果已标记为失败。你可以选择另一结果、向 AI 索取不同链接，或打开来源页面。如果浏览器显示可选择的谱，请复制它并在读谱器中使用“粘贴复制的谱”。" },
            { "Chord chart", "和弦谱" },
            { "Choose a named source first.", "请先选择一个具名来源。" },
            { "Enter an artist, a song title, or both.", "请输入艺术家、歌曲标题，或两者都输入。" },
            { "Finish or cancel the current download before searching again.", "请在再次搜索前完成或取消当前下载。" },
            { " Use Copy reviewed report and paste into your email to ", " 请使用“复制已检查的报告”并将其粘贴到发给 " },
            { ". Paste the report, review it and press Send in your email app.", "。请粘贴报告，检查后在邮件应用中按“发送”。" },
            { "; paste the report and press Send yourself.", "；请自行粘贴报告并按“发送”。" },
            { "Alt+Tab switches to the reader while you test.", "测试时按 Alt+Tab 切换到读谱器。" },
            { "Close test report", "关闭测试报告" },
            { "Copy reviewed feature test report", "复制已检查的功能测试报告" },
            { "Could not copy the report. ", "无法复制报告。" },
            { "Could not open an email draft. ", "无法打开邮件草稿。" },
            { "Feature test results", "功能测试结果" },
            { "Full report copied. Email draft opened to ", "完整报告已复制。邮件草稿已打开，收件人为 " },
            { "Open email draft to the developer", "打开给开发者的邮件草稿" },
            { "Record your observed results here. No music, source paths, account details or settings are collected automatically. Review your typed notes before sharing. Email copies the full report and opens a short draft to ", "请在此记录你观察到的结果。不会自动收集音乐、来源路径、账户详情或设置。请在分享前检查你输入的笔记。“邮件”会复制完整报告并打开一份简短草稿，发给 " },
            { "Report copied.", "报告已复制。" },
            { "Report saved.", "报告已保存。" },
            { "Report was not saved. ", "报告未保存。" },
            { "Save feature test results", "保存功能测试结果" },
            { "Save reviewed feature test report to a chosen file", "将已检查的功能测试报告保存到所选文件" },
            { "SpeakTab feature test report", "SpeakTab 功能测试报告" },
            { "Test report status", "测试报告状态" },
            { "Bowing applies to this event. Choose each pitch in a double stop or chord to mark its finger and string. These are your written choices; SpeakTab does not calculate bowed-string positions or verify that a fingering is playable. Marks export to MusicXML; bow direction does not change the preview sound.", "运弓适用于此事件。请为双音或和弦中的每个音高选择指法与弦，以标记其手指与弦。这些是你书面选择的；SpeakTab 不计算弓弦位置，也不验证指法是否可演奏。标记导出到 MusicXML；弓向不改变预览声音。" },
            { "D C B are the left-foot pedals; E F G A are the right-foot pedals. This writes your seven-pedal setting at the selected position. It does not change entered pitches, check pedal feasibility or retune playback. A lever harp can use Written direction below instead. Upper and lower harp staves are selected during note entry. Piano sustain pedal is a separate feature and is not a harp pedal.", "D、C、B 是左脚踏板；E、F、G、A 是右脚踏板。这会在所选位置写入你的七踏板设置。它不改变已输入的音高，不检查踏板可行性，也不重新调音播放。杠杆竖琴可改用下方的“书面指示”。上下竖琴谱表在音符输入期间选择。钢琴延音踏板是单独功能，不是竖琴踏板。" },
            { "Directions and expression", "指示与表现" },
            { "Harp pedal meaning", "竖琴踏板含义" },
            { "Keep current direction", "保持当前指示" },
            { "Optional written playing direction", "可选书面演奏指示" },
            { "Selected position", "所选位置" },
            { "Selecting a preset replaces the Written direction field; edit it to combine instructions if needed. These words print and export without synthesizing the named technique. Enter every intended pitch yourself for a glissando. Use Expression over passage for a slur, crescendo or diminuendo, and Edit selected event for dynamics, articulation and ties.", "选择预设会替换“书面指示”字段；如需组合指示请编辑它。这些词语会打印与导出，而不合成所命名的技巧。请为滑音自行输入预期的每个音高。请使用“段落上的表现”处理连音线、渐强或渐弱，使用“编辑所选事件”处理力度、发音与延音线。" },
            { "What these marks mean", "这些标记的含义" },
            { "Written direction at this event", "此事件的书面指示" },
            { "Choose piano staff", "选择钢琴谱表" },
            { "Choose staff", "选择谱表" },
            { "Supplied piano staves", "提供的钢琴谱表" },
            { "No reading is available for that command.", "该命令没有可用的读谱。" },
            { "Could not save pasted text: ", "无法保存粘贴的文本：" },
            { "That page is marked as an excerpt or preview. Open a complete score before pasting it as a full reading.", "该页面标记为摘录或预览。请先打开完整乐谱，再将其作为完整读谱粘贴。" },
            { "Note preview unavailable. ", "音符预览不可用。" },
            { "One quoted lyric cannot be silently distributed across several notes. Enter syllables individually or use ChatGPT with the intended alignment.", "一句带引号的歌词不能悄悄分配到多个音符上。请逐个输入音节，或使用 ChatGPT 按预期对齐方式处理。" },
            { "Alignment and separate words", "对齐与分词" },
            { "Only existing vocal notes on staff 1, normal rhythm line 1, with the same measure, beat and duration are matched. Rests, missing or different rhythms are skipped. Existing words stay unless you explicitly allow replacement. This copies words and syllable marks; it does not compose harmonies or force independent voices to sing the same text. Preview lists every destination for review before Apply.", "仅匹配谱表 1、正常节奏线 1 上已有的声乐音符，且小节、拍与时值相同。休止符、缺失或不同的节奏会被跳过。除非你明确允许替换，否则已有词语保留。这会复制词语与音节标记；它不创作和声，也不强制独立声部唱同一文本。预览会在“应用”前列出每个目标以供检查。" },
            { " catalogue matches; ", " 个目录匹配；" },
            { " shown. Select a piece and file, then Download and open. These are source listings; the music has not yet been checked.", " 个已显示。请选择曲目与文件，然后“下载并打开”。这些是来源列表；音乐尚未检查。" },
            { "\r\nMusicXML and MuseScore files contain supplied notes and parts; PDF may need recognition. Choose a full score or a named PDF part in File to download. Keep the original edition so you can supply it with a request for help. A successful download does not establish musical accuracy.", "\r\nMusicXML 与 MuseScore 文件包含提供的音符与声部；PDF 可能需要识别。请在“要下载的文件”中选择完整乐谱或具名的 PDF 声部。请保留原版，以便在请求帮助时提供。下载成功不能证明音乐准确性。" },
            { "Separate recognized scores", "分开识别的乐谱" },
            { "Default note duration", "默认音符时值" },
            { "Entry beat", "输入拍" },
            { "Entry measure", "输入小节" },
            { "Entry part", "输入声部" },
            { "Entry staff", "输入谱表" },
            { "New score", "新建乐谱" },
            { "Cancel repair", "取消修复" },
            { "Choose Rebuild saved reading to join the saved passages. ", "请选择“重建已保存的读谱”以合并已保存的段落。" },
            { "Connect ChatGPT with F4 on the main screen first, or select an API key mode.", "请先在主屏幕上按 F4 连接 ChatGPT，或选择 API 密钥模式。" },
            { "Could not load models: ", "无法加载模型：" },
            { "Enter the selected provider's API key first.", "请先输入所选提供方的 API 密钥。" },
            { "Loading available models…", "正在加载可用模型..." },
            { "Models loaded. Choose a model supporting this file, then Send file to AI for repair.", "模型已加载。请选择支持此文件的模型，然后“发送文件给 AI 修复”。" },
            { "PROVISIONAL READING. No complete repaired score was applied. ", "临时读谱。未应用完整的修复乐谱。" },
            { "Requested coverage is uncertain.", "请求的覆盖范围不确定。" },
            { "Text for chord or lyric charts", "用于和弦或歌词谱的文本" },
            { "Use ChatGPT website (Ctrl+Shift+R)", "使用 ChatGPT 网站 (Ctrl+Shift+R)" },
            { "End beat", "结束拍" },
            { "End measure", "结束小节" },
            { "Ending dynamic", "结束力度" },
            { "Expression", "表情" },
            { "Rhythm line (for slurs)", "节奏线（用于连音线）" },
            { "Start beat", "开始拍" },
            { "Start measure", "开始小节" },
            { "Starting dynamic", "开始力度" },
            { "No matching commands", "没有匹配的命令" },
            { "Instrument keywords for website search", "用于网站搜索的乐器关键词" },
            { "Score lookup source", "乐谱查找来源" },
            { "\r\n\r\nUse numbered dots, six-key Braille or your display. A slash divides measures in numbered entry. A space divides Braille cells by measure. Enter starts the next hand. Tab to Check exercise for feedback.", "\r\n\r\n请使用数字点、六键盲文或你的显示器。斜杠分隔数字输入中的小节。空格按小节分隔盲文方。按 Enter 开始下一手。按 Tab 到“检查练习”获取反馈。" },
            { "Choose Compose with Braille or a lesson with checked practice.", "请选择“用盲文作曲”或一节带检查练习的课程。" },
            { "Choose a lesson with the arrow keys. Tab through its reading explanation, signs and worked example. Enter the practice passage and choose Check exercise for feedback.", "请用方向键选择一课。按 Tab 浏览其阅读说明、符号与实例。请输入练习段落并选择“检查练习”获取反馈。" },
            { "\r\nKeyboard: ", "\r\n键盘：" },
            { "\r\nLocation: ", "\r\n位置：" },
            { "\r\nPress Enter or Run selected command to choose this menu action.", "\r\n按 Enter 或“运行所选命令”选择此菜单操作。" },
            { "Next note position", "下一音符位置" },
            { "Notes entered in this window — waiting for review", "在此窗口中输入的音符——等待检查" },
            { "Enter six string notes high to low, or a supported tuning name. Missing octaves are inferred near standard guitar tuning and disclosed after you use the entry.", "请输入六个弦音（从高到低）或支持的调弦名。缺失的八度会在标准吉他调弦附近推断，并在你使用输入后披露。" },
            { "This is your note, not tuning supplied by the score. Score playback pitches stay unchanged.", "这是你的注释，不是乐谱提供的调弦。乐谱播放音高保持不变。" },
            { "Type Standard, Drop D, DADGAD, half step down, or six high-to-low note names such as E B G D A E. Octaves may be supplied. This changes text-tab practice playback.", "请输入 Standard、Drop D、DADGAD、降半音，或六个从高到低的音名，如 E B G D A E。可提供八度。这会改变文本谱练习播放。" },
            { "Type a tuning name or known string notes for this part. This user note is saved with the reading and does not change score playback.", "请为此声部输入调弦名或已知的弦音。此用户注释随读谱保存，不改变乐谱播放。" },
            { "Local sheet reading stays on this computer and may miss or misread notes. ", "本地乐谱阅读保留在此计算机上，可能会漏读或误读音符。" },
            { "WRITTEN CHATGPT QUESTIONS AND REPAIR\r\nF4 or Settings > ChatGPT > Connect ChatGPT for questions and repair opens ChatGPT account sign-in in your browser. F5 focuses the written question; type it and press Enter to send. F6 focuses the full written answer. Ctrl+Shift+C opens written questions or returns to the score. Ctrl+Alt+M chooses a model for questions in Settings > ChatGPT; the in-app repair window has its own model choice. The saved ChatGPT account connection can also be used for in-app PDF or score repair. This sign-in does not provide the live AI teacher API key.", "书面 ChatGPT 问题与修复\r\n按 F4 或“设置 > ChatGPT > 连接 ChatGPT”提问与修复，可在浏览器中打开 ChatGPT 账户登录。按 F5 聚焦书面问题；输入后按 Enter 发送。按 F6 聚焦完整书面答案。按 Ctrl+Shift+C 打开书面问题或返回乐谱。按 Ctrl+Alt+M 为“设置 > ChatGPT”中的问题选择模型；应用内修复窗口有自己的模型选择。已保存的 ChatGPT 账户连接也可用于应用内 PDF 或乐谱修复。此登录不提供实时 AI 教师 API 密钥。" },
            { "\r\n\r\nThe score file was not changed. Press Ctrl+S to save or update this reading in My readings.", "\r\n\r\n乐谱文件未更改。请按 Ctrl+S 保存或更新此读谱到“我的读谱”。" },
            { " Ctrl+3 opens the explanation. Ctrl+PageDown: next measure; Ctrl+PageUp: previous; Ctrl+G: measure number.", " 按 Ctrl+3 打开说明。Ctrl+PageDown：下一小节；Ctrl+PageUp：上一小节；Ctrl+G：小节编号。" },
            { " Ctrl+P pauses or resumes. Ctrl+Shift+P stops.", " 按 Ctrl+P 暂停或恢复。按 Ctrl+Shift+P 停止。" },
            { " Press Ctrl+S to choose a folder.", " 请按 Ctrl+S 选择文件夹。" },
            { " chord chart text, read only", " 和弦谱文本，只读" },
            { " harmonica tab text, read only", " 口琴谱文本，只读" },
            { " printed chord positions). Each position uses an inferred four-beat practice count.\r\n\r\n", " 个印刷和弦位置）。每个位置使用推断的四拍练习计数。\r\n\r\n" },
            { " score summary, read only", " 乐谱摘要，只读" },
            { ". Press Ctrl+2 to read beats. Ctrl+5 returns to this file path.", "。按 Ctrl+2 阅读拍。按 Ctrl+5 返回此文件路径。" },
            { "Ctrl+P in the reader plays all MIDI parts.", "在读谱器中按 Ctrl+P 播放全部 MIDI 声部。" },
            { "Ctrl+P in the reader plays your reading part.", "在读谱器中按 Ctrl+P 播放你的读谱声部。" },
            { "Up and Down choose a part. Space checks or unchecks it. ", "上/下选择声部。按空格勾选或取消勾选。" },
            { "Up and Down choose a part. Space checks or unchecks it. Speed percent changes the MIDI tempo. Export checked parts saves one MIDI file.", "上/下选择声部。按空格勾选或取消勾选。“速度百分比”更改 MIDI 速度。“导出已勾选的声部”保存一个 MIDI 文件。" },
            { " If the source does not name a picking finger or right-hand pattern, the app cannot supply one as a fact.", " 如果来源未指明拨弦手指或右手模式，应用无法将其作为事实提供。" },
            { " You can still use offline answers or edit and save the wording yourself.", " 你仍可使用离线答案，或自行编辑并保存措辞。" },
            { ". Guitar Pro files can contain several parts. Choose 'Choose another musical part' below to hear a different one.", "。Guitar Pro 文件可包含多个声部。请在下方选择“选择另一乐谱声部”收听不同的声部。" },
            { ". Loading available models.", "。正在加载可用模型。" },
            { ". The original music file was not included. Delivery to the developer has not been confirmed.", "。未包含原音乐文件。尚未确认已送达开发者。" },
            { "ChatGPT is connected. Choose a model if needed, type your question, and press Answer question.", "ChatGPT 已连接。如需请选择模型，输入问题，然后按“回答问题”。" },
            { "ChatGPT paid plan", "ChatGPT 付费方案" },
            { "ChatGPT sign-in succeeded, but this account returned no available models. Offline answers remain available.", "ChatGPT 登录成功，但此账户未返回可用模型。离线答案仍可用。" },
            { "Claude - Anthropic API key", "Claude - Anthropic API 密钥" },
            { "Repair conversation", "修复对话" },
            { "Example: measure 1 beat 1 Acoustic Snare quarter. Ctrl+Enter previews.", "示例：第 1 小节第 1 拍 Acoustic Snare 四分音符。按 Ctrl+Enter 预览。" },
            { "Matching Composer commands", "匹配的作曲命令" },
            { "Use your exercise’s notes. Full words or shorthand work. Ctrl+Enter previews.", "请使用你练习的音符。完整词语或缩写均可。按 Ctrl+Enter 预览。" },
            { "This score has one readable musical part.", "此乐谱有一个可读乐谱声部。" },
            { "Use Up and Down Arrow to choose a part. Press Enter to read it or Escape to return to the current part.", "请用上/下方向键选择声部。按 Enter 阅读，或按 Esc 返回当前声部。" },
            { "Use Up and Down Arrow to choose a part. Press Enter to read it, or Escape to cancel opening.", "请用上/下方向键选择声部。按 Enter 阅读，或按 Esc 取消打开。" },
            { "Linked original is missing; its recorded path was copied for locating it: ", "链接的原件缺失；其记录的路径已复制以便定位：" },
            { "No selected instrument part. General music questions are welcome.", "没有选定的乐器声部。欢迎提出一般音乐问题。" },
            { "The current reading is guitar text tablature. Use supplied strings and frets; do not invent piano hand assignments.", "当前读谱是吉他文本谱。请使用提供的弦与品；不要凭空编造钢琴手指定。" },
            { "\r\nPress Enter or Alt+D to open this website page in your browser. No score or tab is opened or saved in SpeakTab.", "\r\n请按 Enter 或 Alt+D 在浏览器中打开此网站页面。不会在 SpeakTab 中打开或保存乐谱或谱。" },
            { " Enter a song or artist and press Search now.", " 请输入歌曲或艺术家，然后按“立即搜索”。" },
            { ". Based on the site's title or address; page contents have not been verified.", "。基于网站标题或地址；页面内容尚未验证。" },
            { "Address: ", "地址：" },
            { "All music sources is selected. Search now checks tab sources and OpenScore notation collections together. Choose a named source later to narrow a search.", "已选择“全部音乐来源”。“立即搜索”会同时检查谱来源与 OpenScore 乐谱集。稍后可选择具名来源缩小搜索。" },
            { "All music sources selected. Enter an artist or composer, a title, or both, then press Search now.", "已选择全部音乐来源。请输入艺术家或作曲家、标题，或两者，然后按“立即搜索”。" },
            { "All music sources. Search now checks tabs, chord charts and OpenScore notation files. Other notation websites appear as labeled website rows.", "全部音乐来源。“立即搜索”会检查谱、和弦谱与 OpenScore 乐谱文件。其他乐谱网站显示为带标签的网站行。" },
            { "Checked music passed an import check. Select it and press Enter, or choose Download and open. A Website page result opens only in your browser; it does not save or open a score in SpeakTab. If that site offers a supported file, download it there and choose Open downloaded file here. Check the selected part and first measures against the source.\r\n\r\n", "已检查的音乐通过了导入检查。请选择它并按 Enter，或选择“下载并打开”。网站页面结果仅在浏览器中打开；它不会在 SpeakTab 中保存或打开乐谱。如果该网站提供支持的文件，请在那里下载并在此选择“打开已下载文件”。请对照来源检查所选声部与前几小节。\r\n\r\n" },
            { "Choose a source. Each name says whether it offers Guitar Pro files, PDF tabs, text charts, or website pages. GTPtabs is the default for Guitar Pro files.", "请选择来源。每个名称说明它提供 Guitar Pro 文件、PDF 谱、文本谱还是网站页面。GTPtabs 是 Guitar Pro 文件的默认来源。" },
            { "Enter an artist or composer, a title, or both, then Search now. The first search checks tabs, chord charts and notation scores. Ctrl+L moves to results.", "请输入艺术家或作曲家、标题，或两者，然后“立即搜索”。首次搜索检查谱、和弦谱与乐谱。按 Ctrl+L 移到结果。" },
            { "Enter an artist or composer, a title, or both, then choose Search now. Source filter can narrow the search. Checked music can open in SpeakTab; a Website page opens only in your browser and has not been downloaded.", "请输入艺术家或作曲家、标题，或两者，然后选择“立即搜索”。来源筛选可缩小搜索。已检查的音乐可在 SpeakTab 中打开；网站页面仅在浏览器中打开，尚未下载。" },
            { " on Ultimate Guitar", " 在 Ultimate Guitar 上" },
            { "Choose a permitted MusicXML, MuseScore or PDF download on the website, then open the saved file in SpeakTab.", "请在网站上选择允许的 MusicXML、MuseScore 或 PDF 下载，然后在 SpeakTab 中打开保存的文件。" },
            { "Google site search for ", "Google 站内搜索：" },
            { "Notation website search", "乐谱网站搜索" },
            { "Search this notation website for its current scores and parts.", "请在此乐谱网站上搜索其当前乐谱与声部。" },
            { "Each item says when sound begins and whether the score has chord names.", "每项说明声音何时开始以及乐谱是否有和弦名。" },
            { "This part has no written chord names. The reader can describe ", "此声部没有书面和弦名。读谱器可以描述 " },
            { "Use Up and Down Arrow to choose a musical part, then press Enter. ", "请用上/下方向键选择乐谱声部，然后按 Enter。" },
            { "change-to-chord announcements from this score. For chord ", "此乐谱的换和弦播报。对于和弦 " },
            { "changes, open a chord sheet with named chords.", "变化，请打开带具名和弦的和弦谱。" },
            { "its notes, rests, beats and supplied strings or frets, but cannot give dependable ", "其音符、休止符、拍与提供的弦或品，但无法提供可靠的 " },
            { "\r\nPrinted string/fret order. Text spacing alone does not establish exact rhythm or right-hand fingers.", "\r\n印刷弦/品顺序。仅文本间距不能确定确切节奏或右手指法。" },
            { "Delete the bookmark at ", "删除位于 " },
            { "? Its practice note stays.", " 的书签吗？其练习笔记保留。" },
            { "Delete bookmark", "删除书签" },
            { "Could not delete the bookmark. ", "无法删除书签。" },
            { "Choose a positive start measure and an end at or after it.", "请选择正数的起始小节与在其之后的结束小节。" },
            { "There is no complete current loop to keep. Settings unchanged.", "没有完整的当前循环可保留。设置未更改。" },
            { "Choose positive source measure numbers in order. Settings unchanged.", "请按顺序选择正数的原小节编号。设置未更改。" },
            { "Delete the practice work for ", "删除 " },
            { " and reset this lesson? Files you saved or exported separately remain in their folders.", " 的练习成果并重置本课吗？单独保存或导出的文件仍保留在其文件夹中。" },
            { "Delete lesson practice copy", "删除课程练习副本" },
            { "Choose saved readings folder", "选择已保存读谱文件夹" },
            { "Open SpeakTab.exe from the Windows package to set up Braille.", "请从 Windows 安装包中打开 SpeakTab.exe 以设置盲文。" },
            { "Braille setup is ready for ", "盲文设置已就绪，适用于 " },
            { ". Reopen SpeakTab and press Alt+Shift+B from the score.", "。请重新打开 SpeakTab 并在乐谱中按 Alt+Shift+B。" },
            { "Existing SpeakTab scripts are installed for ", "已有 SpeakTab 脚本已安装，适用于 " },
            { ". Ask the author of those scripts to integrate SpeakTab's Braille support.", "。请让那些脚本的作者集成 SpeakTab 的盲文支持。" },
            { "Start JAWS 2026 or 2027 with this Windows account, then run this setup again.", "请先用此 Windows 账户启动 JAWS 2026 或 2027，然后再次运行此设置。" },
            { "Braille setup could not be completed. ", "盲文设置无法完成。" },
            { "\r\nAutomatic waiting expired. Choose downloaded file to continue.", "\r\n自动等待已过期。请选择“选择已下载文件”继续。" },
            { "Open a downloaded score", "打开已下载的乐谱" },
            { "MuseScore opens a website search. Check each edition for a permitted file download and its actual parts.", "MuseScore 打开网站搜索。请检查每个版本是否有允许下载的文件及其实际声部。" },
            { "OpenScore lists files for this collection. Choose a result, then its actual file to download. Check its parts after opening.", "OpenScore 列出本合集的文件。先选一个结果，再选要下载的实际文件。打开后检查其声部。" },
            { "This source opens a classical score website. Check the particular edition and downloadable format there.", "此来源打开古典乐谱网站。请在那里检查具体版本与可下载格式。" },
            { "CPDL opens a choral score website. Check the actual edition, access and downloadable format there.", "CPDL 打开合唱乐谱网站。请在那里检查实际版本、访问方式与可下载格式。" },
            { "The MusicXML example library has practice scores and possible excerpts. Open an individual supported file to inspect it.", "MusicXML 示例库里有练习乐谱，也可能有节选。打开单个支持的文件查看。" },
            { "Recognition needs review", "识别结果需要检查" },
            { "Edit as composition", "编辑为作曲" },
            { "Open score project", "打开乐谱工程" },
            { "Could not load the practice demo. ", "无法加载练习演示。" },
            { "Practice demo", "练习演示" },
            { "Open a Guitar Pro score first, then copy a matching chord chart from a webpage and press Ctrl+Shift+A.", "请先打开一份 Guitar Pro 乐谱，再从网页复制匹配的和弦谱，然后按 Ctrl+Shift+A。" },
            { "Match copied chords", "匹配复制的和弦" },
            { "Could not read copied text. ", "无法读取复制的文本。" },
            { "\r\n\r\nCopy a chord chart for this song and artist, including its opening chord row. Press F2 to find a chart page.", "\r\n\r\n请复制这首歌和这位艺术家的和弦谱，包括开头的和弦行。按 F2 查找谱页。" },
            { "No chord match", "没有匹配的和弦" },
            { "Copied chords matched", "复制的和弦已匹配" },
            { "This PDF has two guitar parts.\r\nYes: read guitar 1, upper tab staves.\r\nNo: read guitar 2, lower tab staves.\r\nCancel: choose another file.\r\nReopen the PDF to change parts.", "此 PDF 有两个吉他声部。\r\n是：读吉他 1，上方六线谱谱表。\r\n否：读吉他 2，下方六线谱谱表。\r\n取消：选择另一个文件。\r\n要换声部请重新打开 PDF。" },
            { "Choose one PDF guitar part", "选择一个 PDF 吉他声部" },
            { "Two different readings were found in this PDF.\r\n\r\n", "此 PDF 里发现了两种不同的读法。\r\n\r\n" },
            { "Yes: Read the named Nashville number chart with supplied lyrics (", "是：读带歌词的纳什维尔数字谱（" },
            { "No: Read selectable string/fret positions (", "否：读可选弦品位置（共 " },
            { " on ", " 个，分布在 " },
            { " of ", " 页（共 " },
            { " PDF pages). This may be incomplete or mistaken; compare it with the PDF.\r\n\r\n", " 页 PDF）。可能不完整或有误，请与 PDF 对照。\r\n\r\n" },
            { "Cancel: Keep the previous reading.", "取消：保留上一次读法。" },
            { "Choose PDF reading", "选择 PDF 读法" },
            { "Custom tuning", "自定义调弦" },
            { "No tablature found", "未找到指板谱" },
            { "Read tab", "读谱" },
            { "No ", "本声部没有 " },
            { " found in this part.", "。" },
            { "Chord changes", "和弦变化" },
            { "Replace ", "替换 " },
            { "?", "吗？" },
            { "Open a tab with Ctrl+O, or paste tab text and press Ctrl+Enter first.", "请先按 Ctrl+O 打开一份指板谱，或粘贴谱文本后按 Ctrl+Enter。" },
            { "Accessible reading saved at ", "无障碍读谱已保存到 " },
            { "Could not save the reading. ", "无法保存读谱。" },
            { "Could not save description text", "无法保存说明文本" },
            { "There is no saved description text file for this reading yet. ", "这份读谱还没有已保存的说明文本文件。" },
            { "Open a tab with Ctrl+O, or press Ctrl+S to save one.", "请按 Ctrl+O 打开一份指板谱，或按 Ctrl+S 保存一份。" },
            { "Saved reading", "已保存的读谱" },
            { "Could not open the saved text file. ", "无法打开已保存的文本文件。" },
            { "Could not open the folder. ", "无法打开文件夹。" },
            { "Show saved reading", "显示已保存的读谱" },
            { "Could not copy the file path. ", "无法复制文件路径。" },
            { "Windows did not allow the Braille music reading lessons to be read. Check the SpeakTab folder permissions.", "Windows 不允许读取盲文音乐阅读课程。请检查 SpeakTab 文件夹权限。" },
            { "Export Braille music", "导出盲文音乐" },
            { "Saved the Braille music as BRF.", "盲文音乐已保存为 BRF。" },
            { "Save Braille music", "保存盲文音乐" },
            { "Some entry is still waiting for review or Apply. Export the already-applied score only? Choose No to finish those notes first.", "仍有条目在等待检查或应用。只导出已应用的乐谱吗？选“否”可先完成那些音符。" },
            { "Export Guitar Pro", "导出 Guitar Pro" },
            { "Use a .musicxml filename for the exported score.", "导出的乐谱请用 .musicxml 文件名。" },
            { "Export Guitar Pro as MusicXML", "把 Guitar Pro 导出为 MusicXML" },
            { "MusicXML saved. Open the exported score in SpeakTab?", "MusicXML 已保存。在 SpeakTab 里打开导出的乐谱吗？" },
            { "Choose the key printed on the harmonica before importing.", "导入前请选择口琴上印的调。" },
            { "Harmonica key", "口琴调" },
            { "Correct music in a copy", "在副本中修正音乐" },
            { "That answer describes a missing app feature. It was queued as an update request; it is not a description of this beat.", "这个回答描述的是应用缺少的功能，已作为更新请求排队；它不是对这一拍的描述。" },
            { "Use answer", "使用答案" },
            { "Save correction", "保存更正" },
            { "Could not save the update request. ", "无法保存更新请求。" },
            { "Request app update", "请求应用更新" },
            { "There are no saved PDF repairs here. A repair appears after its progress is saved.", "这里没有已保存的 PDF 修复。修复保存进度后会出现。" },
            { "Save your score project before leaving?", "离开前保存乐谱工程吗？" },
            { "Unsaved score", "未保存的乐谱" },
            { "Lyrics", "歌词" },
            { "\r\nThe address is in the selected page details.", "\r\n地址在所选页面的详情里。" },
            { "Open music file source", "打开音乐文件来源" },
            { "Could not read the saved profile. ", "无法读取已保存的教师档案。" },
            { "Profile not saved: ", "个人资料未保存：" },
            { "Ctrl+Shift+H opens Guided tutorials in the Reader or Composer. Choose a reading or composing topic for written steps, or choose Braille music reading lessons for its 22 lessons. Written steps explain what to try and what to expect, but do not check your work. Choose Checked practice exercises for general tasks that check results, or Braille music checked exercises for its 23 tasks. Next step and Previous step move within a written topic; Show whole lesson displays every step. Return to SpeakTab to try an action, then return here for the next step.", "按 Ctrl+Shift+H 可在读谱器或作曲器里打开分步教程。选一个读谱或作曲主题看书面步骤，或选盲文音乐阅读课程（22 课）。书面步骤说明试什么、会看到什么，但不检查你的操作。选“已检查练习”做会检查结果的通用任务，或选“盲文音乐已检查练习”做它的 23 项任务。“下一步”和“上一步”在同一主题内移动；“显示整课”显示全部步骤。回到 SpeakTab 试一试，再回来继续下一步。" },
            { "Could not prepare the score context: ", "无法准备乐谱上下文：" },
            { "Prepare repair on ChatGPT website", "在 ChatGPT 网站上准备修复" },
            { "Save project", "保存工程" },
            { "Check this chord", "检查这个和弦" },
            { "Some entry is still waiting for review or Apply. Export the already-applied score only? Choose No to return and finish those notes first.", "仍有条目在等待检查或应用。只导出已应用的乐谱吗？选“否”可回去先完成那些音符。" },

            // ---- round 2 rereview fixes (2026-11-22) ----
            { "SpeakTab - AI teacher", "SpeakTab——AI 教师" },  // RB-01/RM-03
            { "Guide headings", "指南标题" },  // RB-02
            { "Guide section", "指南章节" },  // RB-02
            { "Guide status", "指南状态" },  // RB-02
            { "Choose a heading, then Tab to read.", "选择一个标题，然后按 Tab 键阅读。" },  // RB-02
            { "Choose a guide heading with arrows. Tab to read that section. Open full Word manual provides the native document. Escape returns to the reader.", "用方向键选择指南标题。按 Tab 键阅读该章节。“打开完整 Word 手册”提供原始文档。按 Esc 返回读谱器。" },  // RB-02
            { "Open guide with headings in browser", "在浏览器中打开带标题的指南" },  // RB-02
            { "Open full Word manual", "打开完整 Word 手册" },  // RB-02
            { "Close user guide", "关闭用户指南" },  // RB-02
            { "Introduction topics", "介绍主题" },  // RB-03
            { "Introduction text", "介绍正文" },  // RB-03
            { "Repaired score format", "修复后乐谱格式" },  // RB-04
            { "Sheet music Part", "乐谱声部" },  // RB-05
            { "Sheet music Staff", "乐谱谱表" },  // RB-05
            { "Sheet music Measure", "乐谱小节" },  // RB-05
            { "Chosen bass string", "所选贝斯弦" },  // RB-06
            { "Chosen bass fret", "所选贝斯品" },  // RB-06
            { "Chosen ukulele string", "所选尤克里里弦" },  // RB-06
            { "Chosen ukulele fret", "所选尤克里里品" },  // RB-06
            { "Add chosen bass string and fret to notes sounding together", "将所选贝斯弦与品加入同时发声的音符" },  // RB-06
            { "Add chosen ukulele string and fret to notes sounding together", "将所选尤克里里弦与品加入同时发声的音符" },  // RB-06
            { "Choose a bass string and fret", "选择贝斯弦与品" },  // RB-06
            { "Choose a ukulele string and fret", "选择尤克里里弦与品" },  // RB-06
            { "Guitar string and fret", "吉他弦与品" },  // RB-06 (mode item, was missing too)
            { "Bass string and fret", "贝斯弦与品" },  // RB-06
            { "Ukulele string and fret", "尤克里里弦与品" },  // RB-06
            { "Windows voice", "Windows 语音" },  // RM-01
            { "Windows voice (no API charge)", "Windows 语音（无 API 费用）" },  // RM-01
            { "Search now", "立即搜索(&S)" },  // RM-05
            { "Browse selected website", "浏览所选网站(&W)" },  // RM-05/RB-11
            { "Ultimate Guitar in browser", "在浏览器中打开 Ultimate Guitar(&U)" },  // RM-05
            { "AI search the web", "AI 搜索网络(&A)" },  // RM-05
            { "AI search selected site", "AI 搜索所选网站(&I)" },  // RM-05
            { "Read text from page", "从页面读取文本(&T)" },  // RM-05
            { "AI: find this file", "AI：查找此文件(&L)" },  // RM-05
            { "Paste page address", "粘贴页面地址(&G)" },  // RM-05
            { "Search and import guide", "搜索与导入指南(&E)" },  // RM-05
            { "Open Songs folder", "打开 Songs 文件夹(&O)" },  // RM-05
            { "Cancel download", "取消下载(&X)" },  // RM-05
            { "Open selected page", "打开所选页面(&J)" },  // RM-05
            { "Sign in on site", "在网站上登录(&Q)" },  // RM-05
            { "Read PDF or image with AI", "用 AI 读取 PDF 或图片(&M)" },  // RM-05
            { "Open downloaded file", "打开已下载的文件(&Y)" },  // RM-05
            { "Read downloaded sheet music", "读取已下载的乐谱(&Z)" },  // RM-05
            { "Continue with ChatGPT", "继续使用 ChatGPT(&G)" },  // RM-06
            { "Voice and chord guide", "语音与和弦指南(&Y)" },  // RM-06
            { "Key setup help", "密钥设置帮助(&K)" },  // RM-06
            { "Ask", "提问(&A)" },  // RM-06
            { "Read answer (F6)", "阅读答案 (F6)(&E)" },  // RM-06
            { "Use ChatGPT window", "使用 ChatGPT 窗口(&W)" },  // RM-06
            { "Do action", "执行操作(&O)" },  // RM-06
            { "Locate MuseScore Studio 4 for MusicXML export", "定位用于 MusicXML 导出的 MuseScore Studio 4" },  // RM-08
            { "Export composition as Guitar Pro with a MusicXML master", "将乐曲导出为 Guitar Pro，并以 MusicXML 为母版" },  // RM-08
            { "Save corrected MusicXML copy", "保存修正后的 MusicXML 副本" },  // RM-08
            { "Import edited practice notes from Markdown", "从 Markdown 导入已编辑的练习笔记" },  // RM-08
            { "Choose the file to repair with AI", "选择要用 AI 修复的文件" },  // RM-08
            { "Save editable project and unfinished entry", "保存可编辑工程与未完成的条目" },  // RM-08
            { "Export textual braille — contracted by default", "导出文本盲文——默认使用缩写" },  // RM-08
            { "Choose a Guitar Pro score to export as MusicXML", "选择要导出为 MusicXML 的 Guitar Pro 乐谱" },  // RM-08 sweep-extra
            { "Choose a MusicXML score", "选择 MusicXML 乐谱" },  // RM-08 sweep-extra
            { "Save Braille music as BRF", "将盲文音乐保存为 BRF" },  // RM-08 sweep-extra
            { "Choose a General MIDI SoundFont", "选择通用 MIDI 音色库" },  // RM-08 sweep-extra
            { "Choose the original Guitar Pro score to change parts; saved readings contain one selected part", "选择要更换声部的原始 Guitar Pro 乐谱；已保存的读谱只含一个选定声部" },  // RM-08 sweep-extra
            { "Open provisional reading", "打开临时读谱" },  // RM-09
            { "Open provisional text reading", "打开临时文本读谱" },  // RM-09
            { "Open repaired text reading", "打开修复后的文本读谱" },  // RM-09
            { "Open returned text in reader", "在读谱器中打开返回的文本" },  // RM-09
            // ---- Round 3 (task E): status / loader / announce strings (343 keys) ----
            { "The file is empty.", "文件为空。" },  // E-E-001a
            { "Use bars such as | F | G | or six lines such as e|--0--|, B|--1--|, G|--0--|, D|--2--|, A|--3--|, E|-----|.", "请使用这样的小节，如 | F | G |，或这样的六行谱，如 e|--0--|, B|--1--|, G|--0--|, D|--2--|, A|--3--|, E|-----|。" },  // E-E-001b
            { "The file states a meter other than 4/4; this guide supports four-beat bars only.", "文件标注的拍号不是 4/4；本指南只支持四拍小节。" },  // E-E-002
            { "Numbered bars must begin at 1 and continue in order.", "编号小节须从 1 开始并按顺序连续。" },  // E-E-003
            { "Staff notation was found, but isolated rehearsal letters do not establish a chord chart. Use MusicXML or score recognition for the written notes.", "发现了五线谱记谱，但孤立的排练字母不能构成和弦谱。请对书面音符使用 MusicXML 或乐谱识别。" },  // E-E-004
            { "No explicit chord bars found. A six-string fret tab does not specify dependable chord changes or beats.", "未找到明确的和弦小节。六弦品格谱不能给出可靠的和弦变化或拍子。" },  // E-E-005
            { "Loaded {0} chord positions. The file does not specify exact beats; four-beat practice counts are inferred.", "已加载 {0} 个和弦位置。文件未指定确切拍子；四拍练习拍数是推算的。" },  // E-E-006
            { "The file exceeds the 1,000-bar (4,000-beat) limit.", "文件超过 1,000 小节（4,000 拍）上限。" },  // E-E-007
            { "Unrecognized chord name '{0}' on line {1}.", "无法识别的和弦名“{0}”，在第 {1} 行。" },  // E-E-008
            { "Could not read the tab text. {0}", "无法读取谱文本。{0}" },  // E-E-009
            { "The file could not be read.", "文件无法读取。" },  // E-E-010
            { "Too many reading files already exist in this folder.", "此文件夹中已有太多读谱文件。" },  // E-E-011
            { "Enter exactly six open-string notes from high to low, for example E4 B3 G3 D3 A2 E2.", "请按从高到低的顺序恰好输入六个空弦音，例如 E4 B3 G3 D3 A2 E2。" },  // E-E-012
            { "Could not read note {0}. Use a note name and octave, for example F#3 or Bb2.", "无法读取音符 {0}。请用音名加八度，例如 F#3 或 Bb2。" },  // E-E-013
            { "PDF page count could not be verified.", "PDF 页数无法核实。" },  // E-E-014a
            { "PDF has ", "PDF 共有 " },  // E-E-014b
            { " page", " 页" },  // E-E-014c
            { " pages", " 页" },  // E-E-014d
            { "; selectable text was found on ", "；其中可选取文本在 " },  // E-E-014e
            { " page and ", " 页，和 " },  // E-E-014f
            { " pages and ", " 页，和 " },  // E-E-014g
            { " page was an OCR candidate", " 页是 OCR 候选页" },  // E-E-014h
            { " pages were OCR candidates", " 页是 OCR 候选页" },  // E-E-014i
            { ". These counts do not verify printed notes.", "。这些数字不能证明印刷音符。" },  // E-E-014j
            { "No reliable tab or chord positions were imported. Try reading the printed sheet locally; recognition may miss notes or pages. If still incomplete, optional AI repair of a separate copy may help. The original is preserved. If something sounds or seems wrong, try available AI help or work with a musician or someone who can help correct it.", "未导入可靠的谱或和弦位置。请尝试在本地读印好的乐谱；识别可能漏掉音符或页面。若仍不完整，可选的 AI 修复（修复单独副本）或许有帮助。原件会保留。如果听起来或看起来不对，请尝试现有的 AI 帮助，或请一位会看乐谱的人帮忙纠正。" },  // E-E-015
            { "This is an inferred four-beat chord guide from PDF text, not verified printed notes. If OCR was needed, chord names and lyric alignment may be wrong.", "这是从 PDF 文本推算的四拍和弦指南，不是核实过的印谱。如果用过 OCR，和弦名与歌词对位可能有误。" },  // E-E-016a
            { "Text tab note groups were imported with estimated beat labels, but graphic score pages and exact note timing are not verified.", "已导入文本谱音符组，拍标记是估算的，但图形乐谱页面与确切音符时值未经核实。" },  // E-E-016b
            { "If the music seems wrong, try available AI help or work with someone who can help correct it. F2, then Tab to Read downloaded sheet music and press Enter to open the local sheet reader.", "如果音乐听起来不对，请尝试现有的 AI 帮助，或请一位会看乐谱的人帮忙纠正。按 F2，然后按 Tab 到“读取已下载的乐谱”，按 Enter 打开本地读谱器。" },  // E-E-016c
            { "Open a structured score first.", "请先打开一份结构化乐谱。" },  // E-E-017,D-S3-101
            { "Tuning entry", "调弦输入" },  // E-E-018,D-S3-102
            { "Enter a measure number from 1 to {0}.", "请输入 1 到 {0} 的小节号。" },  // E-E-019
            { "The PDF file was not found.", "未找到 PDF 文件。" },  // E-E-020
            { "The PDF is empty or too large for the built-in reader.", "PDF 为空或太大，内置读谱器打不开。" },  // E-E-021
            { "The selected file is not a PDF.", "所选文件不是 PDF。" },  // E-E-022
            { "The PDF has no readable pages.", "PDF 没有可读页面。" },  // E-E-023
            { "A PDF page has no supported text stream.", "PDF 页面没有支持的文本流。" },  // E-E-024
            { "A PDF page's text stream is missing.", "PDF 页面的文本流缺失。" },  // E-E-025
            { "No selectable text was found in this PDF. A scanned image needs OCR.", "在此 PDF 中未找到可选文本。扫描图片需要 OCR。" },  // E-E-026
            { "Could not read the PDF: {0}", "无法读取 PDF：{0}" },  // E-E-027
            { "Could not open the PDF: {0}", "无法打开 PDF：{0}" },  // E-E-028
            { "This PDF's text format is not supported: {0}", "不支持此 PDF 的文本格式：{0}" },  // E-E-029
            { "The PDF is empty or larger than 25 MB.", "PDF 为空或超过 25 MB。" },  // E-E-030
            { "This PDF has more than 300 pages. Split it into smaller files.", "此 PDF 超过 300 页。请把它拆成更小的文件。" },  // E-E-031
            { "The PDF contains too much text. Split it into smaller files.", "此 PDF 文本太多。请把它拆成更小的文件。" },  // E-E-032
            { "No selectable text was found. A scanned image PDF needs OCR.", "未找到可选文本。扫描图片 PDF 需要 OCR。" },  // E-E-033
            { "Could not extract PDF text: {0}", "无法提取 PDF 文本：{0}" },  // E-E-034
            { "The PDF page has no stream to read.", "PDF 页面没有可读的数据流。" },  // E-E-035
            { "This PDF uses an unsupported stream length.", "此 PDF 使用不支持的数据流长度。" },  // E-E-036
            { "The PDF stream length is invalid.", "PDF 数据流长度无效。" },  // E-E-037
            { "The PDF stream is incomplete.", "PDF 数据流不完整。" },  // E-E-038
            { "The PDF's compressed text stream is damaged.", "PDF 的压缩文本流已损坏。" },  // E-E-039
            { "The PDF text stream is too large.", "PDF 文本流太大。" },  // E-E-040
            { "This PDF uses a text compression method the built-in reader cannot open.", "此 PDF 使用内置读谱器打不开的文本压缩方式。" },  // E-E-041
            { "Automatic OCR could not find the PDF file.", "自动 OCR 未找到 PDF 文件。" },  // E-E-042
            { "Automatic OCR supports up to 30 pages per PDF. Split this file into smaller PDFs.", "自动 OCR 每个 PDF 最多支持 30 页。请把此文件拆成更小的 PDF。" },  // E-E-043
            { "Automatic OCR found more than one million characters. Split this PDF into smaller files.", "自动 OCR 找到超过一百万字符。请把此 PDF 拆成更小的文件。" },  // E-E-044
            { "Automatic OCR found no readable text in this PDF.", "自动 OCR 在此 PDF 中未找到可读文本。" },  // E-E-045
            { "Automatic OCR could not read this PDF: {0}", "自动 OCR 无法读取此 PDF：{0}" },  // E-E-046
            { "Automatic OCR found more than eight images on page {0}.", "自动 OCR 在第 {0} 页找到超过八张图片。" },  // E-E-047
            { "The scanned image on page {0} is too large for automatic OCR.", "第 {0} 页的扫描图片太大，自动 OCR 处理不了。" },  // E-E-048
            { "Automatic OCR could not decode the image on page {0}.", "自动 OCR 无法解码第 {0} 页的图片。" },  // E-E-049
            { "Automatic OCR found no readable words on page {0}. Try a clearer scan at 200 to 300 dots per inch.", "自动 OCR 在第 {0} 页未找到可读文字。请用 200 到 300 dpi 重新扫描一张更清晰的。" },  // E-E-050
            { "Automatic OCR files are missing from this EXE.", "此 EXE 缺少自动 OCR 文件。" },  // E-E-051
            { "Automatic OCR could not prepare its offline files: {0}", "自动 OCR 无法准备其离线文件：{0}" },  // E-E-052
            { "Could not read this PDF: {0}", "无法读取此 PDF：{0}" },  // E-E-053
            { "The PDF reader could not start.", "PDF 读谱器无法启动。" },  // E-E-054
            { "This PDF took more than 90 seconds to read. The import was stopped; the app is still ready.", "此 PDF 读取超过 90 秒。导入已停止；应用仍可用。" },  // E-E-055
            { "The PDF reader stopped unexpectedly. Try a different PDF or extract its text first.", "PDF 读谱器意外停止。请换一个 PDF，或先提取其文本。" },  // E-E-056
            { "The PDF reader did not return readable text.", "PDF 读谱器未返回可读文本。" },  // E-E-057
            { "The PDF reader returned an invalid result.", "PDF 读谱器返回了无效结果。" },  // E-E-058
            { "This PDF contains more than one million text characters.", "此 PDF 包含超过一百万个文本字符。" },  // E-E-059
            { "Could not start the PDF reader: {0}", "无法启动 PDF 读谱器：{0}" },  // E-E-060
            { "Choose a MusicXML score file first.", "请先选择一个 MusicXML 乐谱文件。" },  // E-E-061
            { "The selected MusicXML file was not found.", "未找到所选的 MusicXML 文件。" },  // E-E-062
            { "The selected MusicXML file is empty.", "所选的 MusicXML 文件为空。" },  // E-E-063
            { "This score exceeds the 25 MB MusicXML import limit.", "此乐谱超过 25 MB MusicXML 导入上限。" },  // E-E-064
            { "This XML file is not a MusicXML score. Open a MusicXML .xml, .musicxml, or .mxl file.", "此 XML 文件不是 MusicXML 乐谱。请打开 MusicXML 的 .xml、.musicxml 或 .mxl 文件。" },  // E-E-065
            { "This XML file is not a MusicXML score.", "此 XML 文件不是 MusicXML 乐谱。" },  // E-E-066
            { "The MusicXML score has no readable instrument parts.", "MusicXML 乐谱没有可读的乐器声部。" },  // E-E-067
            { "The selected MusicXML part is no longer available.", "所选的 MusicXML 声部已不可用。" },  // E-E-068
            { "The MusicXML score has no readable measures.", "MusicXML 乐谱没有可读的小节。" },  // E-E-069
            { "The MusicXML score could not be read: {0}", "无法读取 MusicXML 乐谱：{0}" },  // E-E-070
            { "The MusicXML contains invalid XML near line {0}: {1}", "MusicXML 在第 {0} 行附近有无效 XML：{1}" },  // E-E-071
            { "Could not open this MusicXML score: {0}", "无法打开此 MusicXML 乐谱：{0}" },  // E-E-072
            { "Could not inspect this MusicXML score: {0}", "无法检查此 MusicXML 乐谱：{0}" },  // E-E-073
            { "This part exceeds the 10,000-position reading limit.", "此声部超过 10,000 个位置的读取上限。" },  // E-E-074
            { "The selected MusicXML part has no readable beats.", "所选的 MusicXML 声部没有可读的拍子。" },  // E-E-075
            { "Loaded {0} beat positions from {1}.", "已从 {1} 加载 {0} 个拍位置。" },  // E-E-076
            { "No Guitar Pro file path was provided.", "未提供 Guitar Pro 文件路径。" },  // E-E-077
            { "The Guitar Pro file does not exist.", "Guitar Pro 文件不存在。" },  // E-E-078
            { "The Guitar Pro file exceeds the 25 MB import limit.", "Guitar Pro 文件超过 25 MB 导入上限。" },  // E-E-079
            { "Could not open the Guitar Pro file: {0}", "无法打开 Guitar Pro 文件：{0}" },  // E-E-080
            { "The Guitar Pro file is empty.", "Guitar Pro 文件为空。" },  // E-E-081
            { "The file contains no instrument tracks.", "文件不含乐器音轨。" },  // E-E-082
            { "The score exceeds the 64-track or 5,000-measure import limit.", "乐谱超过 64 音轨或 5,000 小节导入上限。" },  // E-E-083
            { "The file contains no readable instrument staves.", "文件不含可读的乐器谱表。" },  // E-E-084
            { "Loaded {0} tracks and {1} measures from {2}.", "已从 {2} 加载 {0} 个音轨、{1} 个小节。" },  // E-E-085
            { "Could not read the Guitar Pro score: {0}", "无法读取 Guitar Pro 乐谱：{0}" },  // E-E-086
            { "No parsed Guitar Pro score was provided.", "未提供已解析的 Guitar Pro 乐谱。" },  // E-E-087
            { "The selected instrument part has no supplied score events.", "所选乐器声部没有提供的乐谱事件。" },  // E-E-088
            { "The selected track exceeds the 10,000-item beat-list limit.", "所选音轨超过 10,000 项拍列表上限。" },  // E-E-089
            { "The selected instrument part has no score events.", "所选乐器声部没有乐谱事件。" },  // E-E-090
            { "Loaded {0} score beats from {1}.", "已从 {1} 加载 {0} 个乐谱拍子。" },  // E-E-091
            { "Could not import this Guitar Pro score: {0}", "无法导入此 Guitar Pro 乐谱：{0}" },  // E-E-092
            { "Could not inspect the Guitar Pro score: {0}", "无法检查 Guitar Pro 乐谱：{0}" },  // E-E-093
            { "Choose a guitar part from this score.", "请从此乐谱中选择一个吉他声部。" },  // E-E-094
            { "Could not start the Guitar Pro importer: {0}", "无法启动 Guitar Pro 导入器：{0}" },  // E-E-095
            { "The Guitar Pro importer could not start.", "Guitar Pro 导入器无法启动。" },  // E-E-096
            { "This Guitar Pro file took more than 20 seconds to read. The import was stopped; the app is still ready.", "此 Guitar Pro 文件读取超过 20 秒。导入已停止；应用仍可用。" },  // E-E-097
            { "The Guitar Pro importer stopped unexpectedly. Try another file or a different Guitar Pro version.", "Guitar Pro 导入器意外停止。请换一个文件，或换一个 Guitar Pro 版本。" },  // E-E-098
            { "Could not read the Guitar Pro part list: {0}", "无法读取 Guitar Pro 声部列表：{0}" },  // E-E-099
            { "The Guitar Pro importer did not return a readable result.", "Guitar Pro 导入器未返回可读结果。" },  // E-E-100
            { "Could not read the Guitar Pro import: {0}", "无法读取 Guitar Pro 导入结果：{0}" },  // E-E-101
            { "This file does not contain a MuseScore score.", "此文件不含 MuseScore 乐谱。" },  // E-E-102
            { "The MuseScore score has no readable instrument part.", "MuseScore 乐谱没有可读的乐器声部。" },  // E-E-103
            { "Choose a MuseScore .mscz or .mscx file.", "请选择一个 MuseScore .mscz 或 .mscx 文件。" },  // E-E-104
            { "This is not a MuseScore .mscz or .mscx file.", "这不是 MuseScore .mscz 或 .mscx 文件。" },  // E-E-105
            { "The MuseScore file was not found.", "未找到 MuseScore 文件。" },  // E-E-106
            { "The MuseScore file is empty.", "MuseScore 文件为空。" },  // E-E-107
            { "This MuseScore file exceeds the 25 MB import limit.", "此 MuseScore 文件超过 25 MB 导入上限。" },  // E-E-108
            { "Could not read the MuseScore file: {0}", "无法读取 MuseScore 文件：{0}" },  // E-E-109
            { "This MuseScore file contains a prohibited XML document type.", "此 MuseScore 文件含有禁用的 XML 文档类型。" },  // E-E-110
            { "The MuseScore score XML is damaged or unsupported: {0}", "MuseScore 乐谱 XML 已损坏或不受支持：{0}" },  // E-E-111
            { "Could not open the MuseScore file: {0}", "无法打开 MuseScore 文件：{0}" },  // E-E-112
            { "The MuseScore file has no score.", "MuseScore 文件没有乐谱。" },  // E-E-113
            { "That instrument part is not in this MuseScore score.", "该乐器声部不在此 MuseScore 乐谱中。" },  // E-E-114
            { "The selected part exceeds the 5,000-bar import limit.", "所选声部超过 5,000 小节导入上限。" },  // E-E-115
            { "Conflicting or unsupported written measure length at bar {0}.", "第 {0} 小节的谱面小节长度冲突或不受支持。" },  // E-E-116
            { "The selected staff exceeds the 10,000-position beat-list limit.", "所选谱表超过 10,000 个位置的拍列表上限。" },  // E-E-117
            { "The selected MuseScore staff contains no readable beats.", "所选的 MuseScore 谱表没有可读的拍子。" },  // E-E-118
            { "Loaded {0} written positions from {1} bars of a MuseScore score.", "已从 MuseScore 乐谱的 {1} 个小节加载 {0} 个书面位置。" },  // E-E-119
            { "Could not read the MIDI file. {0}", "无法读取 MIDI 文件。{0}" },  // E-E-120
            { "This is not identified as harmonica tablature.", "这不是可识别的口琴谱。" },  // E-E-121
            { "In Key printed on the harmonica, choose the letter on your 10-hole diatonic harmonica. Tab to Import and read and press Space. You can also add a line such as 'Harmonica key: C' to the source.", "请按口琴上印的调（In Key），选择你的十孔全音阶口琴上的字母。按 Tab 到“导入并阅读”，按空格。也可以在来源中加一行，如 'Harmonica key: C'。" },  // E-E-122
            { "This tab names more than one harmonica key. Keep one Harmonica key line matching the instrument you will use.", "此谱指定了多个口琴调。请只留一行与你要用的乐器相符的 Harmonica key 行。" },  // E-E-123
            { "Unsupported harmonica key. Choose C, C#, D, Eb, E, F, F#, G, Ab, A, Bb or B.", "不支持的口琴调。请选择 C、C#、D、Eb、E、F、F#、G、Ab、A、Bb 或 B。" },  // E-E-124
            { "This tab names a chromatic or alternate-tuned harmonica. Its hole pitches are not the standard 10-hole Richter mapping. The original text is preserved; no notes were guessed.", "此谱指定的是半音阶口琴或另类调音口琴。其孔位音高不是标准的十孔 Richter 映射。原文已保留；没有猜测任何音符。" },  // E-E-125
            { "This harmonica tab has more than 2,000 positions. Open a shorter passage.", "此口琴谱超过 2,000 个位置。请打开一段较短的。" },  // E-E-126
            { "No supported blow or draw hole numbers were found. The original text remains available in the source editor.", "未找到支持的吹孔或吸孔编号。原文仍可在来源编辑器中查看。" },  // E-E-127
            { "No playable Richter hole pitches were found. Unsupported symbols remain in the original source; no notes were guessed.", "未找到可演奏的 Richter 孔位音高。不支持的符号仍在原文中；没有猜测任何音符。" },  // E-E-128
            { "No chart text was recovered.", "未恢复任何谱文本。" },  // E-E-129
            { "Page text did not produce playable tab or chords.", "页面文本未能生成可演奏的谱或和弦。" },  // E-E-130
            { "The PDF downloaded, but SpeakTab could not import a playable tab or chord chart. Its notation may be embedded images or standard staff notation. It has not been added as a usable song. Open a source page with selectable tab/chord text and use Paste page text, or find a different version.", "PDF 已下载，但 SpeakTab 无法导入可演奏的谱或和弦谱。其记谱可能是嵌入图片或标准五线谱。它未被添加为可用歌曲。请打开一个有可选谱/和弦文本的来源页面并使用“粘贴页面文本”，或找另一个版本。" },  // E-E-131
            { "A measure contains a negative duration.", "某小节含有负时值。" },  // E-E-200
            { "A measure contains too many score items.", "某小节含有过多乐谱项。" },  // E-E-201
            { "A measure has invalid MusicXML divisions.", "某小节的 MusicXML divisions 值无效。" },  // E-E-202
            { "A measure has too many written positions.", "某小节含有过多书面位置。" },  // E-E-203
            { "A note has a negative duration.", "某音符含有负时值。" },  // E-E-204
            { "A part has more than 5,000 measures.", "某声部超过 5,000 小节。" },  // E-E-205
            { "The MXL archive contains too many files.", "MXL 压缩包内有过多文件。" },  // E-E-206
            { "The MXL archive does not contain a MusicXML score.", "MXL 压缩包中没有 MusicXML 乐谱。" },  // E-E-207
            { "The MXL container record is too large.", "MXL 容器记录太大。" },  // E-E-208
            { "The MXL score named by its container record is missing.", "容器记录所指的 MXL 乐谱缺失。" },  // E-E-209
            { "The MusicXML score inside the MXL exceeds 32 MB.", "MXL 内的 MusicXML 乐谱超过 32 MB。" },  // E-E-210
            { "The score expands beyond the import size limit.", "乐谱展开后超出导入大小上限。" },  // E-E-211
            { "The score has more than 64 instrument parts.", "乐谱含有超过 64 个乐器声部。" },  // E-E-212
            { "A MIDI event exceeds its track.", "某 MIDI 事件超出其音轨。" },  // E-E-213
            { "A MIDI event is truncated.", "某 MIDI 事件被截断。" },  // E-E-214
            { "A MIDI track is truncated.", "某 MIDI 音轨被截断。" },  // E-E-215
            { "A MIDI variable-length value exceeds four bytes.", "某 MIDI 变长值超过四个字节。" },  // E-E-216
            { "Expected a Standard MIDI File header.", "需要标准 MIDI 文件头。" },  // E-E-217
            { "Invalid MIDI channel data.", "MIDI 通道数据无效。" },  // E-E-218
            { "Missing MIDI running status.", "缺少 MIDI 持续状态。" },  // E-E-219
            { "Open a format 0 or 1 MIDI file with ticks-per-quarter timing.", "请打开格式 0 或 1、带每四分音符 tick 数的 MIDI 文件。" },  // E-E-220
            { "The MIDI channel list changed. Reopen the file to choose a part.", "MIDI 通道列表已更改。请重新打开文件以选择声部。" },  // E-E-221
            { "The MIDI file contains no playable notes.", "MIDI 文件不含可演奏的音符。" },  // E-E-222
            { "The MIDI file contains too many events.", "MIDI 文件含有过多事件。" },  // E-E-223
            { "The MIDI file exceeds 25 MB.", "MIDI 文件超过 25 MB。" },  // E-E-224
            { "The MIDI header is incomplete.", "MIDI 文件头不完整。" },  // E-E-225
            { "Unsupported MIDI message.", "不支持的 MIDI 消息。" },  // E-E-226
            { "An XML file inside the archive exceeds its safe size limit.", "压缩包内的某 XML 文件超出安全大小上限。" },  // E-E-227
            { "No .mscx score is inside the .mscz archive.", ".mscz 压缩包内没有 .mscx 乐谱。" },  // E-E-228
            { "The archive contains too many files.", "压缩包内有过多文件。" },  // E-E-229
            { "The archive has multiple scores and no index to choose one.", "压缩包有多个乐谱且无索引可供选择。" },  // E-E-230
            { "The archive index does not point to a readable .mscx score.", "压缩包索引未指向可读的 .mscx 乐谱。" },  // E-E-231
            { "The archive index is too large.", "压缩包索引太大。" },  // E-E-232
            { "The score XML exceeds the 20 MB import limit.", "乐谱 XML 超过 20 MB 导入上限。" },  // E-E-233
            { "The Guitar Pro importer returned an invalid result.", "Guitar Pro 导入器返回了无效结果。" },  // E-E-234
            { "The imported reading exceeds transfer capacity; no partial reading was returned.", "导入的读谱超出传输容量；未返回部分读谱。" },  // E-E-235
            { "The importer did not return a readable part list.", "导入器未返回可读的声部列表。" },  // E-E-236
            { "The importer returned an invalid part list.", "导入器返回了无效的声部列表。" },  // E-E-237
            { "The score has an invalid part count.", "乐谱的声部数无效。" },  // E-E-238
            { "The score has more than 10,000 beat positions.", "乐谱含有超过 10,000 个拍位置。" },  // E-E-239
            { "The score transfer has an invalid event count.", "乐谱传输的事件数无效。" },  // E-E-240
            { "The score transfer has an invalid length.", "乐谱传输的长度无效。" },  // E-E-241
            { "Tab text is too large. Split it into files smaller than one million characters.", "谱文本太大。请把它拆成小于一百万字符的文件。" },  // E-E-242
            { "A tab line is over 10,000 characters. Split this tab into shorter sections.", "某谱行超过 10,000 字符。请把此谱拆成更短的段落。" },  // E-E-243
            { "Numbered tablature must preserve six complete string lines labelled 1 through 6, from top to bottom. No string lines were removed or added.", "编号谱须保留六条完整的弦行，从上到下标记为 1 到 6。不得删除或添加弦行。" },  // E-E-244
            { "Numbered tab string labels must be 1, 2, 3, 4, 5, 6 from top to bottom. Reversed, duplicate, missing or mixed pitch/number labels are ambiguous; no partial staff was imported.", "编号谱的弦标记须从上到下为 1、2、3、4、5、6。颠倒、重复、缺失或音高/数字混用的标记含义不明；未导入部分谱表。" },  // E-E-245
            { "This tab has more than 10,000 notes or chords. Split it into smaller files.", "此谱含有超过 10,000 个音符或和弦。请把它拆成更小的文件。" },  // E-E-246
            { "This is not a file in the selected OpenScore collection.", "这不是所选 OpenScore 合集中的文件。" },  // E-E-247
            { "The source returned a webpage rather than a supported score file. Open its source page instead.", "来源返回的是网页而非支持的乐谱文件。请改为打开其来源页面。" },  // E-E-248
            { "The source returned an unsupported file type. Nothing was opened.", "来源返回了不支持的文件类型。什么也没打开。" },  // E-E-249
            { "The chosen musical part is outside this score.", "所选乐谱声部超出此乐谱范围。" },  // E-E-250
            { "Open and save the source reading before exchanging practice notes.", "交换练习笔记前，请先打开并保存来源读谱。" },  // E-E-251
            { "Saved practice state belongs to a different score version.", "已保存的练习状态属于另一版本的乐谱。" },  // E-E-252
            { "The reading changed while preparing the import. No notes saved.", "准备导入时读谱已更改。未保存笔记。" },  // E-E-253
            { "Markdown exceeds 32 MB.", "Markdown 超过 32 MB。" },  // E-E-254
            { "Choose a new filename for the corrected copy.", "请为纠正后的副本选择一个新文件名。" },  // E-E-255
            { "There is no reading to save.", "没有可保存的读谱。" },  // E-E-256
            { "Describe what you want repaired.", "请描述你想修复的内容。" },  // E-E-257
            { "Load models and choose one, or enter a model ID.", "请加载模型并选择一个，或输入一个模型 ID。" },  // E-E-258
            { "ChatGPT is not connected. Connect on the main screen or use a provider API key here.", "ChatGPT 未连接。请在主屏幕上连接，或在此使用提供方 API 密钥。" },  // E-E-259
            { "Enter the selected provider's API key.", "请输入所选提供方的 API 密钥。" },  // E-E-260
            { "The original was changed. Reopen correction from that original so its matching recognized score is included.", "原件已更改。请从该原件重新打开修正，以便包含其匹配的识别乐谱。" },  // E-E-261
            { "Practice demo is ready. Use Left and Right Arrow for beats across all measures; Ctrl+Right jumps to the next measure.", "练习演示已就绪。用左/右方向键按拍移动，可跨所有小节；按 Ctrl+Right 跳到下一小节。" },  // E-E-300
            { " loaded. Left and Right Arrow move through the entire score; Ctrl+Right jumps to the next measure.", " 已加载。用左/右方向键移遍整个乐谱；按 Ctrl+Right 跳到下一小节。" },  // E-E-301
            { " loaded. Left and Right Arrow move through beats across all measures; Ctrl+Right jumps to the next measure.", " 已加载。用左/右方向键按拍移动，可跨所有小节；按 Ctrl+Right 跳到下一小节。" },  // E-E-302
            { " Musical part: ", " 乐谱声部： " },  // E-E-303
            { " This score has ", " 本乐谱有 " },  // E-E-304
            { "No positions found.", "未找到位置。" },  // E-E-305
            { " Press Ctrl+R to review import coverage.", " 请按 Ctrl+R 检查导入覆盖情况。" },  // E-E-306
            { " Reading ", " 正在读 " },  // E-E-307a
            { ". Press Ctrl+T to choose which part to read.", "。请按 Ctrl+T 选择要读的声部。" },  // E-E-307b
            { "If this PDF is a scan, text recognition may take a minute. The reading window remains usable.", "如果此 PDF 是扫描件，文字识别可能需要一分钟。读谱窗口仍可使用。" },  // E-E-308
            { "Please wait.", "请稍候。" },  // E-E-309
            { "Automatic (use the score instrument)", "自动（使用乐谱的乐器）" },  // E-E-310
            { "Preparing acoustic guitar playback. Escape cancels.", "正在准备原声吉他播放。按 Esc 取消。" },  // E-E-311
            { "Preparing music playback. Escape cancels.", "正在准备音乐播放。按 Esc 取消。" },  // E-E-312
            { " Ctrl+Shift+P stops playback.", " 按 Ctrl+Shift+P 停止播放。" },  // E-E-313
            { " percent.", " %。" },  // E-E-314
            { "Description text file saved: ", "描述文本文件已保存： " },  // E-E-315
            { "Playback announcements on.", "播放播报已开启。" },  // E-E-316
            { "Playback announcements quiet.", "播放播报已静音。" },  // E-E-317
            { "ChatGPT speech resumed.", "ChatGPT 语音已恢复。" },  // E-E-318
            { "ChatGPT speech silenced.", "ChatGPT 语音已静音。" },  // E-E-319
            { "AI teacher is still active. Press F9 to stop the teacher and microphone.", "AI 教师仍在运行。按 F9 停止教师与麦克风。" },  // E-E-320
            { "AI teacher setup saved. F8 starts the teacher; F9 stops it.", "AI 教师设置已保存。按 F8 启动教师；按 F9 停止。" },  // E-E-321
            { "Voice control on.", "语音控制已开启。" },  // E-E-322
            { "Voice control did not start. Read the message in Voice control.", "语音控制未能启动。请阅读“语音控制”中的消息。" },  // E-E-323
            { "The pasted tab is too large. Copy a shorter passage.", "粘贴的谱太长。请复制一段较短的。" },  // E-E-324
            { "Music pasted. Press Ctrl+Enter to read it.", "音乐已粘贴。按 Ctrl+Enter 阅读。" },  // E-E-325
            { "Open a reading before jumping to a measure.", "跳到小节前，请先打开一份读谱。" },  // E-E-326
            { "Open a music file with Ctrl+O before saving a reading.", "保存读谱前，请先按 Ctrl+O 打开一个音乐文件。" },  // E-E-327
            { "Playback stopped.", "播放已停止。" },  // E-E-328
            { "Open a chord chart or score before choosing Nashville numbers for this reading.", "为此读谱选择纳什维尔数字前，请先打开和弦谱或乐谱。" },  // E-E-329
            { "Nashville numbers off for this reading. Printed chord names remain unchanged.", "此读谱的纳什维尔数字已关。印刷和弦名保持不变。" },  // E-E-330
            { "Nashville numbers unavailable here: no written major key. Choose a major tonic in Settings, Reading, Nashville numbers. Printed chord names remain unchanged.", "此处纳什维尔数字不可用：没有书面大调调号。请在“设置 > 阅读 > 纳什维尔数字”中选择一个大调主音。印刷和弦名保持不变。" },  // E-E-331
            { "Nashville numbers on for this reading in {0} major. Printed chord names remain beside their numbers.", "此读谱的纳什维尔数字已开，{0}大调。印刷和弦名保留在其数字旁边。" },  // E-E-332
            { "Open a chord chart or score and select a measure first.", "请先打开和弦谱或乐谱并选择一个小节。" },  // E-E-333
            { "No supplied Nashville number and lyric lines were identified. Ctrl+1 reads the complete text.", "未识别出提供的纳什维尔数字与歌词行。按 Ctrl+1 阅读完整文本。" },  // E-E-334,N-N-08
            { "Choose Off, Use written major key, or an explicit major tonic for this reading. ", "请选择“关”、“使用书面大调调号”，或为此读谱指定一个大调主音。" },  // E-E-335
            { "Written major key follows key changes in a score. If the key is missing, minor, or only a signature without a mode, choose the major tonic yourself. ", "书面大调调号会跟随乐谱中的调号变化。如果调号缺失、是小调，或只有调号没有调式，请自行选择大调主音。" },  // E-E-336
            { "SpeakTab keeps each printed chord name and adds its Nashville number. An unfamiliar chord spelling remains unchanged and is labelled unavailable. ", "SpeakTab 会保留每个印刷和弦名并加上其纳什维尔数字。不熟悉的和弦拼写保持不变并标记为不可用。" },  // E-E-337
            { "This choice belongs to the current file and musical part. Tab to Apply and press Space; Escape cancels.", "此选择仅属于当前文件与乐谱声部。按 Tab 到“应用”并按空格；按 Esc 取消。" },  // E-E-338
            { "Pitch labels. ", "音高标注： " },  // E-E-339
            { "Staff and voice labels on.", "谱表与声部标注已开。" },  // E-E-340
            { "Staff and voice labels off.", "谱表与声部标注已关。" },  // E-E-341
            { "Pitch-only reading on. Press Tab for note details.", "仅读音高已开。按 Tab 查看音符详情。" },  // E-E-342
            { "Pitch-only reading off. SpeakTab reading restored.", "仅读音高已关。已恢复 SpeakTab 读谱。" },  // E-E-343
            { "No attribute on line {0}.", "第 {0} 行没有属性。" },  // E-E-344
            { "The original score could not be found. Press Ctrl+T to locate it.", "找不到原始乐谱。请按 Ctrl+T 定位它。" },  // E-E-345
            { "Open the original MIDI file to see all its channel choices.", "请打开原始 MIDI 文件以查看全部通道选项。" },  // E-E-346
            { " for ", "，对应曲目 " },  // E-E-347
            { ". Nothing opened yet.", "。尚未打开任何内容。" },  // E-E-348
            { "Reader SoundFont selected. {0}.", "已选择读谱 SoundFont：{0}。" },  // E-E-349
            { "Could not load SoundFont. {0}", "无法加载 SoundFont。{0}" },  // E-E-350
            { "Using the built-in Reader instrument sounds.", "正在使用内置读谱乐器音色。" },  // E-E-351
            { "Using {0} for Reader playback.", "正在使用{0}作为读谱播放音色。" },  // E-E-352
            { "Original acoustic guitar selected.", "已选择原声吉他。" },  // E-E-353
            { "SoundFont acoustic guitar selected.", "已选择 SoundFont 原声吉他。" },  // E-E-354
            { "Play notes as you move ", "移动时播放音符" },  // E-E-355
            { "Opening the tab page. Press Escape to cancel.", "正在打开谱页面。按 Esc 取消。" },  // E-E-356
            { "Tab import canceled because the source text changed.", "谱导入已取消，因为来源文本已更改。" },  // E-E-357
            { "Tab import canceled.", "谱导入已取消。" },  // E-E-358
            { "Could not import the link. {0}", "无法导入链接。{0}" },  // E-E-359
            { ". Use Left and Right Arrow to read the music.", "。用左/右方向键阅读音乐。" },  // E-E-360
            { "Playback defaults applied to this reading. Speed ", "已将播放默认值应用于此读谱。速度 " },  // E-E-361
            { "Welcome guide will open at startup.", "欢迎指南将在启动时打开。" },  // E-E-362
            { "Welcome guide at startup is off.", "启动时欢迎指南已关。" },  // E-E-363
            { "The welcome guide preference could not be saved.", "欢迎指南偏好未能保存。" },  // E-E-364
            { "Playback defaults saved. Use Apply playback defaults to this reading to hear them now.", "播放默认值已保存。使用“将播放默认值应用于此读谱”可立即听到效果。" },  // E-E-365
            { "Could not save reading preferences: {0}", "无法保存读谱偏好：{0}" },  // E-E-366
            { "Open music before setting a loop.", "设置循环前，请先打开音乐。" },  // E-E-367
            { "Loop start set at {0}. Move to the last position, then press Ctrl+Shift+2 to set the end.", "循环起点已设在{0}。请移到最后一个位置，然后按 Ctrl+Shift+2 设置终点。" },  // E-E-368
            { "Set the loop start first with Ctrl+Shift+1, then choose an end at or after it.", "请先按 Ctrl+Shift+1 设置循环起点，再选择一个在其之后的终点。" },  // E-E-369
            { "Loop enabled from {0} through {1}. Press Ctrl+P to play. Ctrl+Shift+P stops playback; Ctrl+Shift+0 clears the loop.", "循环已启用，从{0}到{1}。按 Ctrl+P 播放。按 Ctrl+Shift+P 停止播放；按 Ctrl+Shift+0 清除循环。" },  // E-E-370
            { "Open a saved music file before using bookmarks.", "使用书签前，请先打开一个已保存的音乐文件。" },  // E-E-371
            { "No bookmark for this version of the file.", "此版本的文件没有书签。" },  // E-E-372
            { "Bookmark saved at {0} for this file.", "书签已保存于此文件的{0}处。" },  // E-E-373
            { "Bookmark unavailable: {0}", "书签不可用：{0}" },  // E-E-374
            { "Bookmark deleted. No bookmarks remain.", "书签已删除。没有剩余书签。" },  // E-E-375
            { "Bookmark deleted.", "书签已删除。" },  // E-E-376
            { "Personal note saved at {0}. Notes are included in saved readings.", "个人笔记已保存于{0}处。笔记包含在已保存的读谱中。" },  // E-E-377
            { "Personal note saved at {0}. It is available when you reopen this file and part.", "个人笔记已保存于{0}处。重新打开此文件与声部时可用。" },  // E-E-378
            { "No saved ", "没有已保存的" },  // E-E-379
            { "practice note ", "练习笔记 " },  // E-E-380
            { "bookmark ", "书签 " },  // E-E-381
            { " in this reading.", " 在此读谱中。" },  // E-E-382
            { "Practice note ", "练习笔记 " },  // E-E-383
            { "Bookmark ", "书签 " },  // E-E-384
            { "Could not go to the saved position: {0}", "无法前往已保存的位置：{0}" },  // E-E-385
            { "Practice-note import stopped: {0}", "练习笔记导入已停止：{0}" },  // E-E-386
            { "The matching original score and part must be open. Markdown brings practice notes to that score; it does not replace the score file. Import adds comments only. Existing notes, music and bookmarks are kept.", "匹配的原始乐谱与声部必须处于打开状态。Markdown 会把练习笔记带到该乐谱；它不会替换乐谱文件。导入只添加注释。已有的笔记、音乐与书签都会保留。" },  // E-E-387
            { "Lesson {0} of {1}. Whole lesson. Audio stopped.", "第{0}课（共{1}课）。整课。音频已停止。" },  // E-E-388
            { "Lesson {0} of {1}. Step {2} of {3}. Audio stopped.", "第{0}课（共{1}课）。第{2}步（共{3}步）。音频已停止。" },  // E-E-389
            { "Reading {0} with local Windows voice. Press Stop audio to interrupt.", "正在用本地 Windows 语音朗读{0}。按“停止音频”可打断。" },  // E-E-390
            { "Finished reading {0}.", "已读完{0}。" },  // E-E-391
            { " The written steps remain available.", " 文字步骤仍可查看。" },  // E-E-392
            { "Section {0} of {1}. Tab to read.", "第{0}节（共{1}节）。按 Tab 阅读。" },  // E-E-393
            { "Could not open the browser guide. ", "无法打开浏览器指南。" },  // E-E-394
            { " Use the guide headings and section text here.", " 请在此使用指南标题与章节文本。" },  // E-E-395
            { "Could not open the Word manual. ", "无法打开 Word 手册。" },  // E-E-396
            { "Windows voice could not speak this reply: {0}", "Windows 语音无法读出此回复：{0}" },  // E-E-397
            { "Teacher could not complete this request: {0}", "教师无法完成此请求：{0}" },  // E-E-398
            { "No repair notes are available for the current reading.", "当前读谱没有可用的修复笔记。" },  // E-E-399
            { ". Ctrl+O opens the corrected copy.", "。按 Ctrl+O 打开纠正后的副本。" },  // E-E-400
            { "This score has no supplied string and fret notation. Read its notes with Full or Concise explanations.", "此乐谱没有提供的弦与品记谱。请用完整或简明讲解阅读其音符。" },  // E-E-401
            { "Full explanations", "完整讲解" },  // E-E-402
            { " selected. Ctrl+3 collects this beat in readable text. Navigation gives essential musical facts; full details collect simultaneous and continuing context.", " 已选。按 Ctrl+3 以可读文本收集此拍。导航提供关键音乐信息；完整详情收集同时与延续的上下文。" },  // E-E-403
            { "contracted", "缩写" },  // E-E-404
            { "uncontracted", "非缩写" },  // E-E-405
            { ". UEB ", "。UEB " },  // E-E-406
            { "; 40 cells, 25 lines per page. Prose descriptions, not braille music or aligned tab. Review on your braille device; disable a second literary translation.", "；每页 40 格、25 行。散文描述，不是盲文音乐或对齐的谱。请在盲文设备上检查；请勿再做第二次文学转译。" },  // E-E-407
            { " at ", "，速度为 " },  // E-E-408
            { " percent speed.", "%。" },  // E-E-409
            { " Timing follows the practice settings.", " 时值遵循练习设置。" },  // E-E-410
            { " No starting tempo was written. The export uses the practice tempo scaled by the export speed.", " 未写入起始速度。导出使用按导出速度缩放的练习速度。" },  // E-E-411
            { " file", " 个文件" },  // E-E-412
            { " ready in ", " 已就绪，位于 " },  // E-E-413
            { " Repaired MusicXML: ", " 已修复的 MusicXML： " },  // E-E-414
            { "Guitar Pro export is already running.", "Guitar Pro 导出正在进行。" },  // E-E-415
            { "Exporting the Guitar Pro score as MusicXML.", "正在将 Guitar Pro 乐谱导出为 MusicXML。" },  // E-E-416
            { "MusicXML saved to ", "MusicXML 已保存到 " },  // E-E-417
            { "Choose a valid full folder path for My readings. The saved folder is unchanged.", "请为“我的读谱”选择一个有效的完整文件夹路径。已保存的文件夹未更改。" },  // E-E-418
            { "New Text saves start in {0}. You can choose another folder in Save reading. My readings keeps earlier and separately chosen folders available.", "新的文本保存将从{0}开始。你可以在“保存读谱”中选择另一个文件夹。“我的读谱”会保留之前与单独选择的文件夹。" },  // E-E-419
            { ". Saved PDF repair loaded. ", "。已加载保存的 PDF 修复。" },  // E-E-420
            { " passages retained. ", " 段已保留。" },  // E-E-421
            { ". Check model and effort, then choose Continue unfinished repair.", "。请检查模型与工作量，然后选择“继续未完成的修复”。" },  // E-E-422
            { "Next: ", "下一步： " },  // E-E-423
            { " passages are saved. ", " 段已保存。" },  // E-E-424
            { "Saved provisional ", "已保存临时 " },  // E-E-425
            { "This result has no selectable parts. ", "此结果没有可选声部。" },  // E-E-426
            { "Missing or uncertain: ", "缺失或不确定： " },  // E-E-427
            { "; full details in F6.", "；完整详情见 F6。" },  // E-E-428
            { "Sending ", "正在发送 " },  // E-E-429
            { ". Repair will appear here. Cancel repair stops waiting.", "。修复将显示在此处。按“取消修复”可停止等待。" },  // E-E-430
            { "Tab to Continue unfinished repair and press Space. SpeakTab requests the remaining passages and keeps the music already received. Press F6 to read the saved report.", "按 Tab 到“继续未完成的修复”并按空格。SpeakTab 会请求剩余段落并保留已收到的音乐。按 F6 阅读已保存的报告。" },  // E-E-431
            { "Alt+U chooses Use latest reading. F6 reads repair details. Opening the reading sends no repair request.", "按 Alt+U 选择“使用最新读谱”。按 F6 阅读修复详情。打开读谱不会发送修复请求。" },  // E-E-432
            { "The targeted retry is finished. Some details remain uncertain. F6 explains what remains. Tab to {0} and press Space, or close the repair window.", "针对性重试已完成。部分详情仍不确定。按 F6 了解剩余内容。按 Tab 到{0}并按空格，或关闭修复窗口。" },  // E-E-433
            { "To retry the selected file, Tab to Retry repair and press Space. ", "要重试所选文件，请按 Tab 到“重试修复”并按空格。" },  // E-E-434
            { "Next step: Repair flagged passages (Alt+G) rechecks the reported issues in this saved repair. ", "下一步：“修复标记段落（Alt+G）”会重新检查此已保存修复中报告的问题。" },  // E-E-435
            { "F6 reads the full report. Tab to {0} and press Space to open the result without sending another request. For your own correction, F8 focuses Message to ChatGPT repair; type the concern, then Ctrl+Shift+Enter requests an actual correction. Ctrl+Enter only sends a discussion message. Editing the initial repair request starts a separate repair.", "按 F6 阅读完整报告。按 Tab 到{0}并按空格可打开结果，不会再发送请求。如需自行修正，按 F8 聚焦“给 ChatGPT 修复的消息”；输入问题后按 Ctrl+Shift+Enter 请求实际修正。Ctrl+Enter 只发送讨论消息。编辑最初的修复请求会开始一次单独的修复。" },  // E-E-436

            // ---- Round 3 (task E §1.6): save / leave-reading flow (10 keys) ----
            { "Save changes to ", "保存对 " },  // S-S-01
            { " before leaving this reading?", " 的更改，然后再离开此读谱？" },  // S-S-02
            { "Save a text reading of ", "离开前保存一份 " },  // S-S-03
            { " before leaving? Your saved practice reminders stay with this score and part.", " 的文本读谱吗？已保存的练习提醒会随此乐谱与声部保留。" },  // S-S-04
            { "Current file: ", "当前文件： " },  // S-S-05
            { "The edited text has no readable music. Copy your edits before leaving.", "编辑后的文本没有可读音乐。离开前请复制你的编辑内容。" },  // S-S-06
            { "Switch cancelled; current reading remains open.", "切换已取消；当前读谱仍处于打开状态。" },  // S-S-07
            { "Your unsaved edits remain open. Nothing was saved or opened.", "你未保存的编辑仍处于打开状态。什么也没保存或打开。" },  // S-S-08
            { "Saved reading could not open; current reading preserved.", "保存的读谱无法打开；当前读谱已保留。" },  // S-S-09
            { "No lesson summary was saved.", "没有保存课程摘要。" },  // S-S-10

            // ---- Round 3 (task C): TabSearchForm (find tabs / chord charts) (186 keys) ----
            { "Search selected tab sources and list public results", "搜索所选谱来源并列出公开结果" },  // C-TS-001
            { "Search only the selected source with AI, then check actual free music files", "仅用 AI 搜索所选来源，再检查实际免费音乐文件" },  // C-TS-003
            { "Extract actual selectable tab or chord text from this page and open it", "从此页面提取实际可选择的谱或和弦文本并打开" },  // C-TS-004
            { "Paste a web address you found and add it to the results list", "粘贴你找到的网址并加入结果列表" },  // C-TS-005
            { "Read the steps for free files, paid charts, and website text", "阅读免费文件、付费谱与网站文本的操作步骤" },  // C-TS-006
            { "Find guitar tabs and chord charts. Checked files and selectable chart text open in SpeakTab; website-only results open in your browser.", "查找吉他谱与和弦谱。已检查的文件与可选择的谱文本在 SpeakTab 中打开；仅限网站的结果在浏览器中打开。" },  // C-TS-009
            { "Enter a song title or artist, choose a Source when useful, then choose Search now. This search focuses on tabs and chord charts. Checked music can open in SpeakTab; a Website page opens only in your browser. Copy selectable tab or chord text and use Paste page text (Ctrl+Shift+V) if no file is offered.", "请输入歌曲标题或艺术家，需要时选择来源，然后选择“立即搜索”。本次搜索聚焦谱与和弦谱。已检查的音乐可在 SpeakTab 中打开；网站页面仅在浏览器中打开。如果没有提供文件，请复制可选择的谱或和弦文本并使用“粘贴页面文本 (Ctrl+Shift+V)”。" },  // C-TS-012
            { "Artist, optional:", "艺术家（可选）：" },  // C-TS-013
            { "Artist or composer, optional:", "艺术家或作曲家（可选）：" },  // C-TS-014
            { "Song title, optional:", "歌曲标题（可选）：" },  // C-TS-015
            { "Piece or song title, optional:", "曲目或歌曲标题（可选）：" },  // C-TS-016
            { "Source filter:", "来源筛选：" },  // C-TS-017
            { "Material:", "材料：" },  // C-TS-018
            { "Artist to search for", "要搜索的艺术家" },  // C-TS-019
            { "Artist or composer to search for", "要搜索的艺术家或作曲家" },  // C-TS-020
            { "Song title to search for", "要搜索的歌曲标题" },  // C-TS-021
            { "Piece or song title to search for", "要搜索的曲目或歌曲标题" },  // C-TS-022
            { "All music sources", "全部音乐来源" },  // C-TS-026
            { "Search tabs, chord charts and notation scores", "搜索谱、和弦谱与乐谱" },  // C-TS-030
            { "Explicit AI web discovery with actual song and import checks; normal search does not use general engines", "明确用 AI 发现网络内容，并做实际歌曲与导入检查；普通搜索不使用通用搜索引擎" },  // C-TS-033
            { "Download the selected music file or save selectable chart text, then open it", "下载所选音乐文件或保存可选择的谱文本，然后打开" },  // C-TS-035
            { "Ask AI to find a downloadable or copyable version of the selected song", "请 AI 为所选歌曲找一个可下载或可复制的版本" },  // C-TS-037
            { "Open the folder containing downloaded individual music files", "打开存放已下载单个音乐文件的文件夹" },  // C-TS-040
            { "Cancel the current download", "取消当前下载" },  // C-TS-041
            { "Open the selected tab page in the system browser", "在系统浏览器中打开所选谱页面" },  // C-TS-042
            { "Open the provider's official sign-in page or homepage in the system browser", "在系统浏览器中打开提供方的官方登录页面或主页" },  // C-TS-043
            { "Import selectable tab or chord text only; pictures and interactive players need a file instead, Control Shift V", "仅导入可选择的谱或和弦文本；图片与交互式播放器需要改用文件（Ctrl+Shift+V）" },  // C-TS-044
            { "Recover a saved webpage PDF or image with AI; choose the file and review before sending", "用 AI 恢复已保存的网页 PDF 或图片；请先选择文件并在发送前检查" },  // C-TS-045
            { "Choose a downloaded PDF, Guitar Pro, MuseScore, MusicXML, or text file", "选择一个已下载的 PDF、Guitar Pro、MuseScore、MusicXML 或文本文件" },  // C-TS-046
            { "Read a purchased piano or classical PDF, scanned sheet, or MusicXML score", "读取已购买的钢琴或古典 PDF、扫描乐谱或 MusicXML 乐谱" },  // C-TS-047
            { "Close tab search", "关闭谱搜索" },  // C-TS-048
            { "Results — Enter opens checked music in SpeakTab or a labeled website page in your browser:", "结果——按 Enter 在 SpeakTab 中打开已检查的音乐，或在浏览器中打开带标签的网站页面：" },  // C-TS-049
            { "Selected page details, including access and import guidance:", "所选页面详情，包括访问方式与导入指引：" },  // C-TS-053
            { "GTPtabs Guitar Pro files selected. Enter the song and artist, then Search now. Choose another source for PDF tabs, text charts, or website pages. Ctrl+Shift+V opens Paste page text.", "已选择 GTPtabs Guitar Pro 文件。请输入歌曲与艺术家，然后按“立即搜索”。如需 PDF 谱、文本谱或网站页面，请选择其他来源。按 Ctrl+Shift+V 打开“粘贴页面文本”。" },  // C-TS-058
            { "Guitar Pro mySongBook website selected. Search now opens its song catalog in your browser. Protected catalog scores are not imported directly.", "已选择 Guitar Pro mySongBook 网站。“立即搜索”会在浏览器中打开其歌曲目录。受保护的目录乐谱不会直接导入。" },  // C-TS-066
            { "Source selected: ", "已选择来源：" },  // C-TS-082
            { "Public lookup stopped after ", "公开查找已停止，用时" },  // C-TS-083,COORD-C/D->D
            { " seconds. Browser search and any already found results remain available.", "秒。浏览器搜索与已找到的结果仍可用。" },  // C-TS-083,COORD-C/D->D
            { " import-checked music result", "条已检查导入的音乐结果" },  // C-TS-084
            { " browser search option", "个浏览器搜索选项" },  // C-TS-085
            { " ready now.", "已就绪。" },  // C-TS-085
            { " Still checking ", "还在检查" },  // C-TS-086
            { " search sources.", "个搜索来源。" },  // C-TS-086
            { " lookups were incomplete or unavailable; details follow.", "次查找未完成或不可用" },  // C-TS-087
            { " No importable music was confirmed. Nothing was downloaded and no website was opened. Check the spelling or choose a labeled Website page result. A failed lookup does not mean the music is unavailable; details follow.", "未确认有可导入的音乐。没有下载任何内容，也没有打开任何网站。请检查拼写，或选择一条带标签的网站页面结果。一次查找失败并不意味着这首音乐没有；详情如下。" },  // C-TS-088
            { " No importable music was confirmed. Nothing was downloaded and no website was opened. Check the artist and title spelling, try Guided search with AI, or explicitly choose Ultimate Guitar in browser. A failed lookup does not mean the song is unavailable; details follow.", "未确认有可导入的音乐。没有下载任何内容，也没有打开任何网站。请检查艺术家与标题拼写、试试 AI 引导搜索，或明确选择“在浏览器中打开 Ultimate Guitar”。一次查找失败并不意味着这首歌没有；详情如下。" },  // C-TS-089
            { " candidate pages were excluded by the song match, material, access, incomplete coverage or import checks.", "个候选页面因歌曲匹配、材料、访问方式、覆盖不完整或导入检查而被排除。" },  // C-TS-090
            { " Guided search with AI is available by button. General web search is available only through AI search the web. Verified music counts are arrangements, including alternate versions.", "可按按钮使用 AI 引导搜索。通用网络搜索只能通过“AI 搜索网络”使用。核实的音乐数量按编配计算，包括不同版本。" },  // C-TS-091
            { " were excluded because they already failed, did not match the material filter, or came from an unavailable import source. ", "个因既往失败、与材料筛选不符或来自不可用的导入来源而被排除。" },  // C-TS-093
            { "Rejected before import: ", "导入前已排除：" },  // C-TS-094
            { " access/source or prior failures, ", "个访问/来源或既往失败，" },  // C-TS-094
            { " material filter, ", "个材料筛选，" },  // C-TS-094
            { " artist/title mismatch. ", "个艺术家/标题不匹配。" },  // C-TS-094
            { " candidate pages failed actual import checks. ", "个候选页面未通过实际导入检查。" },  // C-TS-095
            { "No usable result passed these checks; that is not proof the song is unavailable. Try Search now for direct public-source checks, review spelling, or paste readable page text with Ctrl+Shift+V.", "没有可用结果通过这些检查；这不能证明这首歌没有。请用“立即搜索”做直接公开来源检查、检查拼写，或用 Ctrl+Shift+V 粘贴可读的页面文本。" },  // C-TS-096
            { "Select checked music and press Enter or Alt+D to download and open.", "请选择已检查的音乐并按 Enter 或 Alt+D 下载并打开。" },  // C-TS-096b
            { " No music has been saved yet.", "尚未保存任何音乐。" },  // C-TS-097
            { "\r\nChoose another result or AI: find this file for different links.\r\n\r\n", "\r\n请选择另一条结果，或用“AI：查找此文件”找不同链接。\r\n\r\n" },  // C-TS-099
            { "Source: ", "来源：" },  // C-TS-100
            { "Link type: ", "链接类型：" },  // C-TS-100
            { "Material: ", "材料：" },  // C-TS-100
            { "Access: ", "访问方式：" },  // C-TS-101
            { "Access label: ", "访问方式标签：" },  // C-TS-101
            { ". For AI and live listings, verify current terms on the source page.\r\n", "。对于 AI 与实时列表，请在来源页面核实当前条款。\r\n" },  // C-TS-101
            { "Reading: ", "读谱：" },  // C-TS-102,COORD
            { "Source guidance: ", "来源指引：" },  // C-TS-103
            { "Download and open checks the file or looks for download links and selectable notation on the page. AI: find this file can find alternatives. ", "“下载并打开”会检查文件，或查找页面上的下载链接与可选择的记谱。“AI：查找此文件”可以找替代项。" },  // C-TS-104
            { "Files are saved individually in: ", "文件逐个保存在：" },  // C-TS-104
            { " Sign in on Ultimate Guitar with your membership if needed. No score was saved.", "如有需要，请用你的会员在 Ultimate Guitar 上登录。没有保存乐谱。" },  // C-TS-105
            { " This is a site-restricted browser search. No score was saved.", "这是受限于网站的浏览器搜索。没有保存乐谱。" },  // C-TS-106
            { "The address is available here to copy if the browser did not open: ", "如果浏览器没有打开，地址在此可供复制：" },  // C-TS-111
            { "access or purchase page", "访问或购买页面" },  // C-TS-112
            { "Ultimate Guitar sign-in and download", "Ultimate Guitar 登录与下载" },  // C-TS-113
            { "AI description, not a completed download: ", "AI 描述，不是已完成的下载：" },  // C-TS-115
            { "Download and open checks the response before saving. A tab listing does not establish a complete picking arrangement or exact strumming rhythm.", "“下载并打开”会在保存前检查响应。一条谱列表不能证明是完整的拨弦编配或准确的扫弦节奏。" },  // C-TS-116
            { "Checking source", "正在检查来源" },  // C-TS-117
            { "Paste page text is available if the browser has a readable chart.", "如果浏览器中有可读的谱，可以使用“粘贴页面文本”。" },  // C-TS-117
            { "Cited source from AI web search.", "引自 AI 网络搜索的来源。" },  // C-TS-118
            { "Check this file or page using Download and open.", "请用“下载并打开”检查此文件或页面。" },  // C-TS-119
            { "AI web search source", "AI 网络搜索来源" },  // C-TS-120
            { "Page address supplied", "提供的页面地址" },  // C-TS-121
            { " — website search; tab and chord pages", "— 网站搜索；谱与和弦谱页面" },  // C-TS-122
            { " — website catalog; protected scores", "— 网站目录；受保护乐谱" },  // C-TS-123
            { " — paid arrangements; check PDF access", "— 付费编配；请确认 PDF 访问方式" },  // C-TS-124
            { " — website or member library", "— 网站或会员曲库" },  // C-TS-125
            { " — Guitar Pro files", "— Guitar Pro 文件" },  // C-TS-126
            { " — chord charts", "— 和弦谱" },  // C-TS-127
            { " — PDF tabs", "— PDF 谱" },  // C-TS-128
            { " — text tabs or chords", "— 文本谱或和弦谱" },  // C-TS-129
            { "Website page, no imported score — ", "网站页面，无导入乐谱 —" },  // C-TS-130
            { ". Enter opens browser.", "。按 Enter 打开浏览器。" },  // C-TS-131
            { "Checked music - ", "已检查的音乐 -" },  // C-TS-132
            { "Download failed — ", "下载失败 —" },  // C-TS-133
            { " (source listing)", "（来源列表）" },  // C-TS-134
            { " — file link", "— 文件链接" },  // C-TS-135
            { " — page; check download or text", "— 页面；请检查下载或文本" },  // C-TS-136
            { "Type unconfirmed", "类型未确认" },  // C-TS-138
            { "Tab", "六线谱" },  // C-TS-139
            { "Tab and chords", "六线谱与和弦谱" },  // C-TS-141
            { "Access unconfirmed", "访问方式未确认" },  // C-TS-142,D-S3-117
            { "Lesson", "课程" },  // C-TS-145
            { "Search page", "搜索页面" },  // C-TS-146
            { "Public selectable chord charts.", "公开可选和弦谱。" },  // C-TS-147
            { "Checked pages supply chord positions, not picking tab. Practice counts may be inferred.", "已检查的页面提供和弦位置，不是拨弦谱。练习拍数可能是推断的。" },  // C-TS-148
            { "Selectable tab text imported through this reader.", "可选择的谱文本通过本读谱器导入。" },  // C-TS-149
            { "Read text from page imports actual text. Check each imported chart for complete positions and sections.", "从页面读取文本会导入实际文本。请检查每份导入的谱，确认位置与段落完整。" },  // C-TS-150
            { "Public selectable tab text. Each page is checked by this reader before it appears as a result.", "公开可选择的谱文本。每页在作为结果出现之前都会经本读谱器检查。" },  // C-TS-151
            { "Read the available coverage; if sections seem missing or wrong, try available AI help or ask someone who can help correct them.", "请查看现有覆盖范围；如果段落似乎缺失或有误，请尝试现有的 AI 帮助，或请能帮忙纠正的人协助。" },  // C-TS-152
            { "Public tab and chord pages. Each candidate is checked for importable music before it appears.", "公开谱与和弦页面。每个候选页在出现之前都会检查是否有可导入的音乐。" },  // C-TS-153
            { "If strings or sections seem wrong, try available AI help or work with a musician. Timing and full-song coverage may be uncertain.", "如果弦或段落似乎有误，请尝试现有的 AI 帮助，或与乐手一起处理。时值与整首歌的覆盖范围可能不确定。" },  // C-TS-154
            { "A PDF download was checked; inspect each offered file separately.", "已检查过一次 PDF 下载；请逐个检查每个提供的文件。" },  // C-TS-155
            { "A PDF may offer a part choice; rhythm and technique details can remain limited. One import does not certify a site.", "一份 PDF 可能提供声部选择；节奏与技巧细节可能仍然有限。一次导入不能证明整个网站可靠。" },  // C-TS-156
            { "Public text notation; separate from the paid Musicnotes publisher.", "公开文本记谱；与付费的 Musicnotes 出版方无关。" },  // C-TS-157
            { "Text tabs can supply fret positions, but spacing does not establish exact rhythm.", "文本谱可以提供品位位置，但间距不能确定准确节奏。" },  // C-TS-158
            { "Paid arrangements include guitar TAB and chord charts. A personal purchase does not necessarily include a PDF.", "付费编配包括吉他谱与和弦谱。个人购买不一定包含 PDF。" },  // C-TS-159
            { "For this reader, check that your selected arrangement includes a PDF download or PDF add-on. Purchase and download on Musicnotes, then choose Open downloaded file here.", "对本读谱器而言，请确认所选编配包含 PDF 下载或 PDF 附加项。请在 Musicnotes 上购买并下载，然后在此选择“打开已下载的文件”。" },  // C-TS-160
            { "Creator lessons include fingerstyle arrangements and, on some pages, free PDF tabs.", "作者课程包括指弹编配，部分页面有免费 PDF 谱。" },  // C-TS-161
            { "Download and open checks the page for a linked PDF. The app verifies the response before saving it.", "“下载并打开”会检查页面是否有链接的 PDF。应用会在保存前验证响应。" },  // C-TS-162
            { "Public text tabs and chord charts. Some artist names are indexed surname first.", "公开文本谱与和弦谱。有些艺术家姓名按姓在前收录。" },  // C-TS-163
            { "Open the song page and copy its chart. A tab shows string and fret positions; a chord chart may have no picking or strumming pattern.", "请打开歌曲页面并复制其谱。谱会显示弦与品位位置；和弦谱可能没有拨弦或扫弦型。" },  // C-TS-164
            { "Song pages list downloadable Guitar Pro arrangements.", "歌曲页面列出可下载的 Guitar Pro 编配。" },  // C-TS-165
            { "Use the song page's Download link, then Open downloaded file. Choose a single acoustic or lead guitar part in the reader.", "请使用歌曲页面的下载链接，然后选择“打开已下载的文件”。在读谱器中选择单个原声吉他或主音吉他声部。" },  // C-TS-166
            { "Song pages include chord charts, text tabs, and lessons. Check the actual notation on the selected page.", "歌曲页面包括和弦谱、文本谱与课程。请检查所选页面上的实际记谱。" },  // C-TS-167
            { "Copy selectable chart text. Chord names alone do not establish a picking or strumming pattern.", "请复制可选择的谱文本。仅凭和弦名不能确定拨弦或扫弦型。" },  // C-TS-168
            { "Search chord charts and text guitar tabs on E-Chords.", "在 E-Chords 上搜索和弦谱与文本吉他谱。" },  // C-TS-169
            { "Copy the chart or tab from the page. Confirm whether it contains fret rows or only chord names.", "请从页面复制谱或和弦谱。请确认它包含品位行，还是只有和弦名。" },  // C-TS-170
            { "Look in the creator's video description for linked tabs or chord sheets.", "请在作者视频简介中查找链接的谱或和弦谱。" },  // C-TS-171
            { "A lesson video is not itself an imported tab. Open any creator-provided chart or download link and check its format and access.", "课程视频本身不是导入的谱。请打开作者提供的任何谱或下载链接，检查其格式与访问方式。" },  // C-TS-172
            { "The search link opens web results limited to Ultimate Guitar. Sign in from Ultimate Guitar's own website if needed.", "搜索链接会打开仅限 Ultimate Guitar 的网络结果。如有需要，请在 Ultimate Guitar 自己的网站上登录。" },  // C-TS-173
            { "Community chord and plain tab pages may be selectable text. Pro and Official scores may need a subscription, and importing those interactive scores has not been verified.", "社区和弦谱与普通谱页面可能是可选择的文本。Pro 与 Official 乐谱可能需要订阅，而且导入这些交互式乐谱尚未验证过。" },  // C-TS-174
            { "This source opens a song and artist search on Songsterr.", "此来源会在 Songsterr 上打开歌曲与艺术家搜索。" },  // C-TS-175
            { "Interactive score pages can be viewed there. Copying or downloading a score for this reader depends on what that page offers; do not assume that viewing it gives a file.", "交互式乐谱页面可以在那里查看。能否为本读谱器复制或下载一份乐谱，取决于该页面提供什么；不要以为看了就有文件。" },  // C-TS-176
            { "Open JustinGuitar song lessons in your browser. Its own library has song filters and account access.", "请在浏览器中打开 JustinGuitar 歌曲课程。它自己的曲库有歌曲筛选与账号访问。" },  // C-TS-177
            { "Public lessons may contain chords or a tab excerpt. Some full tabs or practice tools may require an account or subscription. Copy selectable text or open a file you are allowed to download.", "公开课程可能包含和弦或谱摘录。有些完整谱或练习工具可能需要账号或订阅。请复制可选择的文本，或打开你获准下载的文件。" },  // C-TS-178
            { "Open Lauren Bateman song lessons and chord charts in your browser.", "请在浏览器中打开 Lauren Bateman 歌曲课程与和弦谱。" },  // C-TS-179
            { "Public lessons can teach chord changes and picking. Some charts are images; Lauren's FAQ says her site does not distribute PDF copies of its song chord charts. A visible lesson is not automatically an importable file.", "公开课程可以教和弦转换与拨弦。有些谱是图片；Lauren 的常见问题说她的网站不分发歌曲和弦谱的 PDF 副本。看得见的课程不自动就是可导入的文件。" },  // C-TS-180
            { "The search link uses a web search limited to ChordLines pages.", "搜索链接使用仅限 ChordLines 页面的网络搜索。" },  // C-TS-181
            { "Many public chord pages show selectable chord names above lyrics. With no printed beat timing, this reader supplies a practice count and labels it as inferred.", "许多公开和弦页面在歌词上方显示可选择的和弦名。没有印出的拍点时值，本读谱器会提供一个练习拍数，并标注为推断值。" },  // C-TS-182
            { "The search link opens web results limited to GTPtabs. A song page can offer a downloadable Guitar Pro file.", "搜索链接会打开仅限 GTPtabs 的网络结果。歌曲页面可能提供可下载的 Guitar Pro 文件。" },  // C-TS-183
            { "GTPtabs lists free downloadable Guitar Pro files, including GP3 and GPX examples. Download one from its song page, then choose Open downloaded file here. A listing alone does not prove that this reader interpreted that particular score correctly.", "GTPtabs 列出免费可下载的 Guitar Pro 文件，包括 GP3 与 GPX 示例。请从歌曲页面下载一个，然后在此选择“打开已下载的文件”。仅凭一条列表不能证明本读谱器正确解读了那份乐谱。" },  // C-TS-184
            { "The search link opens web results limited to Guitar Pro's site. Its mySongBook catalog has an artist or song search box.", "搜索链接会打开仅限 Guitar Pro 网站的网络结果。它的 mySongBook 目录有艺术家或歌曲搜索框。" },  // C-TS-185
            { "The separate free tabs pack may include downloadable Guitar Pro files. The mySongBook subscription catalog itself says its protected scores cannot be exported or saved for this reader; its Free Tab of the Day is for use in Guitar Pro.", "另外的免费谱包可能包含可下载的 Guitar Pro 文件。mySongBook 订阅目录本身说明，其受保护乐谱无法导出或保存供本读谱器使用；它的 Free Tab of the Day 只能在 Guitar Pro 中使用。" },  // C-TS-186
            { "Search the teacher's actual free score library.", "请搜索这位老师实际的免费乐谱库。" },  // C-TS-187
            { "Free lesson PDFs are offered only after their current file passes import. Classical repertoire; no promise of pop-song coverage.", "免费课程 PDF 只有在其当前文件通过导入后才提供。曲目为古典；不保证覆盖流行歌曲。" },  // C-TS-188
            { "Search actual lesson pages, then check for a free downloadable PDF.", "请搜索实际课程页面，再检查是否有免费可下载的 PDF。" },  // C-TS-189
            { "Some lessons sell their tabs elsewhere. Only a free file that passes import is listed; a free video alone is not a free tab.", "有些课程的谱在别处出售。只有通过导入的免费文件才会被列出；单是免费视频不等于免费谱。" },  // C-TS-190
            { "Song lessons and classical tab scores; most copyrighted song lessons have no downloadable tab.", "歌曲课程与古典谱；多数有版权的歌曲课程没有可下载的谱。" },  // C-TS-191
            { "Look above the lesson videos for an actual PDF link. Technique lessons and classical pieces may supply free PDFs.", "请在课程视频上方查找实际 PDF 链接。技巧课程与古典曲目可能提供免费 PDF。" },  // C-TS-192
            { "Open your own course library in the browser; account contents are not searched by SpeakTab.", "请在浏览器中打开你自己的课程库；SpeakTab 不搜索账号内容。" },  // C-TS-193
            { "Course asset availability depends on the lesson and your access.", "课程资料是否提供，取决于课程与你的访问权限。" },  // C-TS-194
            { "Open your membership in the browser; account contents are not searched by SpeakTab.", "请在浏览器中打开你的会员内容；SpeakTab 不搜索账号内容。" },  // C-TS-195
            { "Downloadable lesson resources are separate from licensed on-screen-only songs.", "可下载的课程资料与仅限屏幕查看的授权歌曲是分开的。" },  // C-TS-196
            { "Open the provider's PDF download library and check the current file. Some lesson links may be unavailable.", "请打开提供方的 PDF 下载库并检查当前文件。有些课程链接可能不可用。" },  // C-TS-197
            { "An offered PDF may import or need recovery. A file link does not certify musical accuracy.", "提供的一份 PDF 可能可以导入，也可能需要修复。文件链接不能证明音乐准确。" },  // C-TS-198
            { "Search the wider web with the selected engine, without limiting results to this app's source list.", "请用所选搜索引擎搜索更广泛的网络，不限于本应用的来源列表。" },  // C-TS-199
            { "Open a song page to check whether it contains tablature, chord names, a lesson, or a downloadable score.", "请打开歌曲页面，检查它是否包含谱、和弦名、课程或可下载的乐谱。" },  // C-TS-200
            { "To search, enter an artist or composer, a title, or both, then choose Search now. Ctrl+L focuses the results. Read Selected page details when a result's material or access is unclear.\r\n\r\n", "要搜索，请输入艺术家或作曲家、标题，或两者，然后选择“立即搜索”。按 Ctrl+L 聚焦结果。当结果的材料或访问方式不清楚时，请阅读“所选页面详情”。\r\n\r\n" },  // C-TS-209
            { "If a website shows selectable tab or chord text, press Ctrl+A then Ctrl+C when the page contains only the music; on a mixed page, select just the music text and press Ctrl+C. In the Reader, press Ctrl+2 to focus Notes and chords, then Ctrl+V to import the copied text. Chord names alone do not supply a melody or a picking pattern, and text spacing may not give exact rhythm.\r\n\r\n", "如果网站显示可选择的谱或和弦文本，当页面只有音乐时请按 Ctrl+A 再按 Ctrl+C；如果是混合页面，请只选中音乐文本再按 Ctrl+C。在读谱器中，按 Ctrl+2 聚焦“音符与和弦”，然后按 Ctrl+V 导入复制的文本。仅凭和弦名不能提供旋律或拨弦型，文本间距也可能给不出准确节奏。\r\n\r\n" },  // C-TS-211
            { "Ultimate Guitar's community text may be selectable. Its Pro or Official interactive scores may require access and may not offer an exportable file. Sign in and check download options on the source website. SpeakTab does not purchase music or search your private account library.\r\n\r\n", "Ultimate Guitar 的社区文本可能是可选择的。它的 Pro 或 Official 交互式乐谱可能需要访问权限，也可能不提供可导出的文件。请在来源网站上登录并查看下载选项。SpeakTab 不购买音乐，也不搜索你的私人账号曲库。\r\n\r\n" },  // C-TS-212
            { "Downloaded music folder: ", "已下载音乐文件夹：" },  // C-TS-213
            { "The selected link leads to an excerpt or preview. Nothing was saved.", "所选链接指向摘录或预览。没有保存任何内容。" },  // C-TS-220
            { "The site's download link returned to a page already checked.", "网站的下载链接返回到了已检查过的页面。" },  // C-TS-221
            { "The selected page is an excerpt or preview. Nothing was saved.", "所选页面是摘录或预览。没有保存任何内容。" },  // C-TS-222
            { "This address did not expose selectable tab or chord text. Open source page, copy the visible music, and choose Paste page text. For a PDF or image use File > Open (Ctrl+O or Alt+F, then O) in the main reader.", "此地址没有提供可选择的谱或和弦文本。请打开来源页面，复制可见的音乐，并选择“粘贴页面文本”。PDF 或图片请在主读谱器中使用“文件、打开（Ctrl+O 或 Alt+F，然后按 O）”。" },  // C-TS-223
            { "This page did not provide a supported file or selectable chart text. It may need browser access or a different source.", "此页面没有提供支持的文件或可选择的谱文本。它可能需要浏览器访问或换一个来源。" },  // C-TS-224
            { "The linked page is an excerpt or preview. Nothing was saved.", "链接的页面是摘录或预览。没有保存任何内容。" },  // C-TS-225
            { "This source is marked as an excerpt or preview. Nothing was saved.", "此来源被标记为摘录或预览。没有保存任何内容。" },  // C-TS-226
            { "The selected source led through too many pages without a music file.", "所选来源经过太多页面仍未找到音乐文件。" },  // C-TS-227
            { "The site did not finish responding within 45 seconds. Try another result or open its page.", "网站没有在 45 秒内完成响应。请试另一条结果或打开其页面。" },  // C-TS-228
            { "Guitar Pro file exceeds the 25 MB limit.", "Guitar Pro 文件超过 25 MB 上限。" },  // C-TS-233
            { "Validated downloaded reading: ", "已验证下载的读谱：" },  // C-TS-234
            { "Import failed; reading preserved. ", "导入失败；读谱已保留。" },  // C-TS-234b
            { " When the site offers a supported file, save it and choose Open downloaded file here, or press Ctrl+O in the Reader. Check the imported music against its source.", "如果网站提供支持的文件，请保存它并在此选择“打开已下载文件”，或在读谱器中按 Ctrl+O。请将导入的音乐与来源对照检查。" },  // C-A-01,COORD-A/D->D
            { "Choose an import-checked result here, or inspect the source page for an offered Guitar Pro download. A listing does not establish complete or accurate music.", "在此选择一个经导入检查的结果，或查看来源页面是否有提供的 Guitar Pro 下载。列表本身不能证明音乐完整或准确。" },  // C-A-02,COORD-A/D->D
            { "For selectable tab or chord text, copy the music and use Paste page text (Ctrl+Shift+V). Chord names do not supply a melody or picking pattern, and text spacing may not give exact rhythm.", "对于可选的谱或和弦文本，请复制音乐并使用“粘贴页面文本 (Ctrl+Shift+V)”。和弦名不能提供旋律或拨弦节奏，文本间距也可能无法给出准确节奏。" },  // C-A-03,COORD-A/D->D
            { "Check the lesson page for an actual PDF download. A free lesson or video does not guarantee a free score.", "请查看课程页面是否有实际的 PDF 下载。免费课程或视频不保证有免费乐谱。" },  // C-A-04,COORD-A/D->D
            { "Open the provider in your browser and sign in there if needed. Community tab or chord text may be selectable; Pro or Official interactive viewing may not include an exportable file. Use a supported download only where offered.", "请在浏览器中打开该提供方，必要时在那里登录。社区谱或和弦文本可能可选；Pro 或 Official 互动查看可能不含可导出的文件。仅在提供时使用支持的下载。" },  // C-A-05,COORD-A/D->D
            { "Check whether the selected page offers a downloadable Guitar Pro file. Access to a protected mySongBook score does not guarantee export into SpeakTab.", "请查看所选页面是否提供可下载的 Guitar Pro 文件。受保护的 mySongBook 乐谱能访问，不保证能导出到 SpeakTab。" },  // C-A-06,COORD-A/D->D
            { "Open the lesson page and check whether it offers a downloadable PDF. Some resources may require separate access.", "请打开课程页面，查看是否提供可下载的 PDF。部分资源可能需要单独访问权限。" },  // C-A-07,COORD-A/D->D
            { "Use the provider's PDF download library and check the actual file. Some lesson links may be unavailable.", "请使用该提供方的 PDF 下载库并检查实际文件。部分课程链接可能不可用。" },  // C-A-08,COORD-A/D->D
            { "Open your own course in the provider's browser or app. SpeakTab does not search private course contents. Check whether this lesson offers a PDF or Guitar Pro file; a video alone is not an importable score.", "请在提供方的浏览器或应用中打开你自己的课程。SpeakTab 不搜索私人课程内容。请查看本课是否提供 PDF 或 Guitar Pro 文件；仅有视频不是可导入的乐谱。" },  // C-A-09,COORD-A/D->D
            { "Open your own lesson in the provider's browser or app. Check its offered resources; a membership does not guarantee a downloadable score for every lesson.", "请在提供方的浏览器或应用中打开你自己的课程。请查看其提供的资源；会员资格不保证每课都有可下载的乐谱。" },  // C-A-10,COORD-A/D->D
            { "Open the lesson and check for an actual selectable chart or supported file. A visible lesson or video alone does not supply an importable score.", "请打开课程，查看是否有实际可选的谱或支持的文件。仅能看到课程或视频，并不能提供可导入的乐谱。" },  // C-A-11,COORD-A/D->D
            { "Check the source page for an actual supported file or selectable music text. A search result is not an imported score.", "请查看来源页面是否有实际支持的文件或可选音乐文本。搜索结果不是已导入的乐谱。" },  // C-A-12,COORD-A/D->D
            { "Guitar Pro score", "Guitar Pro 乐谱" },  // C-AppB
            { "Structured score", "结构化乐谱" },  // C-AppB
            { "Text tab or chord chart", "文本谱或和弦谱" },  // C-AppB
            { "Format unconfirmed", "格式未确认" },  // C-AppB

            // ---- Round 3 (task D): sweep — Nashville text chart, command palette, HelpForm, TabSiteSearch, SourceDownloadHelp (135 keys) ----
            { "Read the complete supplied chart with a screen reader or Braille display. Ctrl+1 returns to this text. Ctrl+Alt+Y reads the current source line's Nashville numbers and lyrics. No musical bar or beat timing was verified.", "用读屏软件或盲文显示器阅读完整提供的谱表。Ctrl+1 回到本文本。Ctrl+Alt+Y 读当前源行的纳什维尔数字与歌词。未验证音乐小节或拍时值。" },  // D-S3-01
            { "Supplied Nashville numbers and lyrics loaded as text. Ctrl+1 reads the chart; Ctrl+Alt+Y reads one source line.", "已作为文本加载提供的纳什维尔数字与歌词。Ctrl+1 读谱表；Ctrl+Alt+Y 读一个源行。" },  // D-S3-02
            { "This text chart has printed number chords and lyrics, but no verified musical measures or beats.", "这份文本谱有印刷数字和弦与歌词，但没有已验证的音乐小节或拍。" },  // D-S3-03
            { "Supplied Nashville numbers and lyrics are available by source line. No musical bar or beat timing was verified.", "提供的纳什维尔数字与歌词可按源行查看。未验证音乐小节或拍时值。" },  // D-S3-04
            { "Text chart loaded with ", "已加载文本谱，共" },  // D-S3-05
            { " number-and-lyric lines. Ctrl+1 reads the chart; Ctrl+Alt+Y reads the selected source line. No musical bar or beat timing was verified.", "条数字与歌词行。Ctrl+1 读谱表；Ctrl+Alt+Y 读所选源行。未验证音乐小节或拍时值。" },  // D-S3-06
            { "Chart line chords and lyrics", "谱行和弦与歌词" },  // D-S3-07,COORD
            { "Printed Nashville numbers and supplied lyrics for the selected source line", "所选源行的印刷纳什维尔数字与提供的歌词" },  // D-S3-08
            { "To inspect another source line, press Ctrl+1, move with Up or Down Arrow, then press Ctrl+Alt+Y again.", "要查看另一源行，请按 Ctrl+1，用上/下方向键移动，再按一次 Ctrl+Alt+Y。" },  // D-S3-09
            { "No supplied Nashville number and lyric line was found.", "未找到提供的纳什维尔数字与歌词行。" },  // D-S3-10
            { "Source text line ", "源文本第" },  // D-S3-11
            { ". Printed Nashville numbers: ", "行。印刷纳什维尔数字：" },  // D-S3-12
            { ". Supplied lyrics: ", "。提供的歌词：" },  // D-S3-13
            { ". This source line is not a verified musical measure; no bar or beat timing was supplied.", "。该源行不是已验证的音乐小节；未提供小节或拍时值。" },  // D-S3-14
            { "Move to previous beat or note group", "移到上一拍或音符组" },  // D-S3-15
            { "Move to next beat or note group", "移到下一拍或音符组" },  // D-S3-16
            { "Read previous simultaneous string or note", "读上一个同时发声的弦或音符" },  // D-S3-17
            { "Read next simultaneous string or note", "读下一个同时发声的弦或音符" },  // D-S3-18
            { "First note group", "第一个音符组" },  // D-S3-19
            { "Last note group", "最后一个音符组" },  // D-S3-20
            { "Copy current explanation", "复制当前讲解" },  // D-S3-21
            { "Paste copied music or ordinary text", "粘贴复制的音乐或普通文本" },  // D-S3-22
            { "Submit measure number", "提交小节号" },  // D-S3-23
            { "Confirm selected musical part", "确认所选乐谱声部" },  // D-S3-24,COORD-S3-103
            { "Inspect selected pattern", "查看所选节奏型" },  // D-S3-25
            { "Choose selected search result", "打开所选搜索结果" },  // D-S3-26
            { "Focus search query", "定位到搜索查询框" },  // D-S3-27
            { "Focus search results", "定位到搜索结果列表" },  // D-S3-28
            { "Send typed ChatGPT question", "发送输入的 ChatGPT 问题" },  // D-S3-29
            { "Send AI repair", "发送 AI 修复" },  // D-S3-30
            { "Focus AI repair answer", "定位到 AI 修复答案" },  // D-S3-31
            { "Ask about current reading", "询问当前读谱" },  // D-S3-32
            { "Read full review answer", "阅读完整审阅答案" },  // D-S3-33
            { "Import pasted music", "导入粘贴的音乐" },  // D-S3-34
            { "Move between controls", "在控件之间移动" },  // D-S3-35
            { "Activate focused button or menu item", "激活获得焦点的按钮或菜单项" },  // D-S3-36
            { "Close dialog or stop playback", "关闭对话框或停止播放" },  // D-S3-37
            { "Switch between reader and tutorial", "在读谱器与教程之间切换" },  // D-S3-38
            { "Score list", "乐谱列表" },  // D-S3-39
            { "Score list or measure selector", "乐谱列表或小节选择器" },  // D-S3-40
            { "Score list, reading field, or editable tab", "乐谱列表、阅读字段或可编辑谱" },  // D-S3-41
            { "Go to bar or measure field", "转到小节字段" },  // D-S3-42
            { "Choose musical part window", "选择乐谱声部窗口" },  // D-S3-43,COORD-S3-103
            { "Written picking and strumming window", "拨弦与扫弦文字窗口" },  // D-S3-44
            { "Find music or F2 search result list", "查找音乐或 F2 搜索结果列表" },  // D-S3-45
            { "Find music or F2 search window", "查找音乐或 F2 搜索窗口" },  // D-S3-46
            { "Ask ChatGPT question box", "ChatGPT 提问框" },  // D-S3-47
            { "Repair music with AI in SpeakTab window", "在 SpeakTab 中用 AI 修复音乐窗口" },  // D-S3-48
            { "Reading review question field", "读谱审阅提问字段" },  // D-S3-49
            { "Reading review window", "读谱审阅窗口" },  // D-S3-50
            { "Paste copied webpage tab window", "粘贴复制的网页谱窗口" },  // D-S3-51
            { "Reader and app dialogs", "读谱器与应用对话框" },  // D-S3-52
            { "Reader, chat, and app dialogs", "读谱器、聊天与应用对话框" },  // D-S3-53
            { "Windows task switcher", "Windows 任务切换器" },  // D-S3-54
            { "Use after Ctrl+2 focuses the score.", "在 Ctrl+2 聚焦乐谱后使用。" },  // D-S3-55
            { "Use within the selected beat or note group.", "在所选拍或音符组内使用。" },  // D-S3-56
            { "Moves to a printed or supported inferred chord change.", "移到谱面写明或可推断的和弦变化处。" },  // D-S3-57
            { "Moves to the start of the reading.", "移到读谱开头。" },  // D-S3-58
            { "Moves to the end of the reading.", "移到读谱结尾。" },  // D-S3-59
            { "Copies the selected position's explanation. Ctrl+3 opens it as selectable text.", "复制所选位置的讲解。Ctrl+3 以可选文本打开。" },  // D-S3-60
            { "Ctrl+PageUp is the menu shortcut and also works elsewhere in the reader.", "Ctrl+PageUp 是菜单快捷键，在读谱器其他地方也可用。" },  // D-S3-61
            { "Ctrl+PageDown is the menu shortcut and also works elsewhere in the reader.", "Ctrl+PageDown 是菜单快捷键，在读谱器其他地方也可用。" },  // D-S3-62
            { "From the score, imports copied music. In an editable text field, pastes text normally.", "在乐谱里，导入复制的音乐。在可编辑文本字段里，正常粘贴文本。" },  // D-S3-63
            { "First use Ctrl+G or Navigate > Jump to bar or measure, then enter the number.", "先按 Ctrl+G，或用“导航 > 跳到小节”，再输入号码。" },  // D-S3-64
            { "Open Navigate > Choose musical part (Ctrl+T; Alt+N, then 1), select a part, then press Enter.", "打开“导航 > 选择乐谱声部 (Ctrl+T；Alt+N，然后按 1)”，选一个声部，然后按 Enter。" },  // D-S3-65,COORD-S3-103
            { "First open Navigate > Written picking and strumming.", "先打开“导航 > 拨弦与扫弦文字”。" },  // D-S3-66
            { "Opens Checked music in SpeakTab or a labeled Website page in your browser.", "在 SpeakTab 中打开已检查的音乐，或在浏览器中打开标为网站页面的页面。" },  // D-S3-67
            { "First open File > Find music (Alt+F, then F), or press F2 to search tabs and chord charts.", "先打开“文件 > 查找音乐 (Alt+F，然后按 F)”，或按 F2 搜索谱与和弦谱。" },  // D-S3-68
            { "Opens the paste-page-text action in search.", "在搜索中打开粘贴页面文本操作。" },  // D-S3-69
            { "F5 focuses the question. Enter sends only while this box has focus.", "F5 聚焦问题。仅当此框获得焦点时，Enter 才发送。" },  // D-S3-70
            { "First open File > PDF and score repair > Repair with AI (Alt+F, then 9, then R).", "先打开“文件 > PDF 与乐谱修复 > 用 AI 修复 (Alt+F，然后按 9，再按 R)”。" },  // D-S3-71
            { "Ctrl+R opens the older reading review window. F5 opens ChatGPT for questions about the reading.", "Ctrl+R 打开旧版读谱审阅窗口。F5 打开 ChatGPT 询问读谱问题。" },  // D-S3-72
            { "First open File > Use tabs and chord charts from the clipboard > Paste copied webpage tab (Ctrl+Shift+V; Alt+F, then 0, then P). Tab to Import text and press Space.", "先打开“文件 > 使用剪贴板中的谱与和弦谱 > 粘贴复制的网页谱 (Ctrl+Shift+V；Alt+F，然后按 0，再按 P)”。按 Tab 到“导入文本”并按空格。" },  // D-S3-73
            { "The focused window determines the next control.", "获得焦点的窗口决定下一个控件。" },  // D-S3-74
            { "A list may use Enter for its own documented action.", "列表可能用 Enter 执行其已说明的操作。" },  // D-S3-75
            { "Escape closes a dialog; in chat it stops and returns to the score. With score focus and chat closed, it stops playback.", "Esc 关闭对话框；在聊天中，它停止并返回乐谱。焦点在乐谱且聊天已关闭时，它停止播放。" },  // D-S3-76
            { "The Guided tutorials window may stay open while the reader is used.", "使用读谱器时，引导教程窗口可以保持打开。" },  // D-S3-77
            { "SpeakTab - Keyboard help", "SpeakTab - 键盘帮助" },  // D-S3-78
            { "Keyboard help text", "键盘帮助文本" },  // D-S3-79
            { "SpeakTab - Help for this screen", "SpeakTab - 本屏帮助" },  // D-S3-80
            { "Help for this screen", "本屏帮助" },  // D-S3-81
            { "SpeakTab - Speech tools", "SpeakTab - 语音工具" },  // D-S3-82
            { "Speech tools and central Help", "语音工具与集中帮助" },  // D-S3-83
            { "SpeakTab - Reader status", "SpeakTab - 读谱器状态" },  // D-S3-84
            { "How to find usable guitar tabs", "如何找到可用的吉他谱" },  // D-S3-85
            { "How to find usable tabs", "如何找到可用的谱" },  // D-S3-86
            { "SpeakTab - Composing reference", "SpeakTab - 作曲参考" },  // D-S3-87
            { "Composing reference", "作曲参考" },  // D-S3-88
            { "SpeakTab - Score information", "SpeakTab - 乐谱信息" },  // D-S3-89
            { "Score information: key, time signature, capo, tuning and tempo", "乐谱信息：调、拍号、变调夹、定弦与速度" },  // D-S3-90
            { "Find notation source guide", "查找记谱来源指南" },  // D-S3-91
            { "SpeakTab - Braille music reading lessons", "SpeakTab - 盲文音乐阅读课程" },  // D-S3-92
            { "Reading status and warnings:", "读谱状态与警告：" },  // D-S3-94
            { "Question about this file or selected beat:", "关于此文件或所选拍的问题：" },  // D-S3-95
            { "Answer mode:", "回答模式：" },  // D-S3-96
            { "Short beat announcement you can correct:", "可纠正的简短拍播报：" },  // D-S3-97
            { "Full explanation you can correct; this is exported to text:", "可纠正的完整讲解；将导出为文本：" },  // D-S3-98
            { "Save a separate reading copy", "保存一份单独的读谱副本" },  // D-S3-99
            { "Choose the original MusicXML or MuseScore file; a saved reading contains one selected part", "选择原始 MusicXML 或 MuseScore 文件；已保存的读谱只含一个所选声部" },  // D-S3-100
            { " readable musical parts. Ctrl+T lists and chooses them.", "个可读乐谱声部。Ctrl+T 列出并选择。" },  // D-S3-103,COORD-S3-103
            { " Ctrl+T opens supported part choices when the original score contains them.", "当原始乐谱包含声部时，Ctrl+T 打开支持的声部选项。" },  // D-S3-104
            { " Tab timing is inferred: one practice beat per hole symbol.", "谱表时值是推断的：每个孔符号算一个练习拍。" },  // D-S3-105
            { " Unsupported tab symbols have no assigned sound; Ctrl+R explains.", "不支持的谱符号没有指定音色；Ctrl+R 有说明。" },  // D-S3-106
            { " Repaired text reading. No selectable parts. Ctrl+T lets you choose a playable score.", "已修复的文本读谱。没有可选声部。Ctrl+T 可选择可演奏的乐谱。" },  // D-S3-107
            { " Ctrl+S offers reading copies. Ctrl+Shift+Y saves a practice reminder for this file and part.", "Ctrl+S 提供读谱副本。Ctrl+Shift+Y 为此文件与声部保存练习提醒。" },  // D-S3-108
            { "Guide opened in your browser. Use its heading navigation. Alt+Tab returns to SpeakTab.", "指南已在浏览器中打开。用标题导航。Alt+Tab 返回 SpeakTab。" },  // D-S3-109
            { "The Word manual is missing. Extract the complete SpeakTab package and keep its Guides folder with SpeakTab.exe.", "Word 手册缺失。请解压完整的 SpeakTab 软件包，并将 Guides 文件夹与 SpeakTab.exe 放在一起。" },  // D-S3-110
            { "Word manual opened. Alt+Tab returns to SpeakTab.", "Word 手册已打开。Alt+Tab 返回 SpeakTab。" },  // D-S3-111
            { "The introduction preference could not be saved. Settings > Show welcome guide at startup remains available.", "欢迎指南偏好未能保存。“设置 > 启动时显示欢迎指南”仍可用。" },  // D-S3-112
            { "Retired command; use Settings or Help", "已停用命令；请用“设置”或“帮助”" },  // D-S3-139
            { "Return to score, keep this window open (Ctrl+2)", "返回乐谱，保持此窗口打开 (Ctrl+2)" },  // D-S3-140
            { "Move through sections and strings", "按段落与弦移动" },  // D-S3-141
            { "Repaired score format, Alt+T", "修复后乐谱格式，Alt+T" },  // D-S3-142
            { "Browser only", "仅浏览器" },  // D-S3-113
            { "Public catalogue file", "公开目录文件" },  // D-S3-114
            { "Public chart page", "公开谱页面" },  // D-S3-115
            { "Free file listing", "免费文件列表" },  // D-S3-116
            { "Actual music is checked before listing.", "列出前已检查实际音乐。" },  // D-S3-118
            { "Public file listing", "公开文件列表" },  // D-S3-119
            { "Purchase on Musicnotes. Verify this arrangement offers a downloadable PDF, including any PDF add-on, before paying. After purchase, use Open downloaded file. Standard notation needs music recognition; it is not guitar tab.", "在 Musicnotes 上购买。付款前请确认此编排提供可下载的 PDF（含 PDF 附加项）。购买后请用“打开已下载文件”。标准记谱需要音乐识别，不是吉他谱。" },  // D-S3-120
            { "Check that the arrangement includes a PDF download before buying.", "购买前请确认该编排包含 PDF 下载。" },  // D-S3-121
            { "Search listing. Download and open checks whether this page has a usable file or chart.", "搜索列表。“下载并打开”会检查此页是否有可用文件或谱。" },  // D-S3-122
            { "Site listing; Download and open checks the actual notation before saving.", "网站列表；“下载并打开”会在保存前检查实际记谱。" },  // D-S3-123
            { "The site lists a Guitar Pro download. Download and open checks the actual file.", "该网站列有 Guitar Pro 下载。“下载并打开”会检查实际文件。" },  // D-S3-124
            { "The site lists a selectable chart. Download and open checks and saves its notation.", "该网站列有可选谱。“下载并打开”会检查并保存其记谱。" },  // D-S3-125
            { "Browser search", "浏览器搜索" },  // D-S3-126
            { "Direct artist catalog", "直接艺术家目录" },  // D-S3-127
            { "Direct source lookup", "直接来源查找" },  // D-S3-128
            { "Live artist catalog", "实时艺术家目录" },  // D-S3-129
            { "Live paid arrangement listing", "实时付费编排列表" },  // D-S3-130
            { "Live song catalog", "实时歌曲目录" },  // D-S3-131
            { "OpenScore notation file", "OpenScore 记谱文件" },  // D-S3-132
            { "This is a website search for notation, not a checked music file. Enter opens the website; no score is saved.", "这是针对记谱的网站搜索，不是已检查的音乐文件。按 Enter 打开网站；不保存乐谱。" },  // D-S3-133
            { "Candidate check could not complete; try another source.", "候选检查未能完成；请试另一个来源。" },  // D-S3-134
            { "A lookup could not complete. Try another search button.", "一次查找未能完成。请试另一个搜索按钮。" },  // D-S3-137

            // ---- Round 3 (task A §3.2): 1.0.78 Nashville text-chart strings not covered by D (2 keys) ----
            { "Text-only source is open. Printed Nashville number chords and lyrics remain available when present. No musical bars, beats, note pitches or voicings were imported. Ask about the supplied text or request separately labelled accompaniment suggestions.", "已打开纯文本来源。印刷的纳什维尔数字和弦与歌词（如有）仍可用。未导入音乐小节、拍、音高或声部编配。请询问所提供的文本，或另外请求单独标注的伴奏建议。" },  // N-N-12
            { "The opened text is readable with Ctrl+1 in the Reader. No musical bars or beat timing were verified. A connected answer provider can discuss any supplied chord symbols and lyrics or suggest a new accompaniment separately.", "打开的文本可在读谱器中用 Ctrl+1 阅读。未验证音乐小节或拍时值。已连接的答复提供方可以讨论所提供的任何和弦符号与歌词，或另外建议一种新的伴奏。" },  // N-N-13

            // ---- Round 3 (impl): TabLink display mappings found during wiring (T-4/T-5 verification) ----
            { "Notation score", "记谱乐谱" },  // impl-T4
            { "Standard notation", "标准记谱" },  // impl-T5
            { "Music content checked", "已检查的音乐内容" },  // impl-T4
            { "Free", "免费" },  // impl-T4

            // ---- Round 3 (impl): TabSiteSearch inline result fields the ledgers missed ----
            { "OpenScore supplies downloadable notation files for this collection.", "OpenScore 为此合集提供可下载的记谱文件。" },  // impl-TSS
            { "The selected file is checked before it appears as Checked music.", "所选文件在作为已检查的音乐出现之前会经过检查。" },  // impl-TSS
            { "Public web discovery; requires actual import check.", "公开网络发现；需要实际导入检查。" },  // impl-TSS
            { "This page is listed only after its current music passes the importer.", "此页面只有在其当前音乐通过导入器后才会被列出。" },  // impl-TSS
            { "The catalogue lists ", "目录列有 " },  // impl-TSS
            { ". SpeakTab checks the file before offering it as music.", "。SpeakTab 会在将其作为音乐提供之前检查文件。" },  // impl-TSS
            { "Search Ultimate Guitar with your own membership. This row is a browser search, not a downloadable score. If the site offers a supported file, download it there and use Open downloaded file.", "请用你自己的会员在 Ultimate Guitar 上搜索。此行是浏览器搜索，不是可下载的乐谱。如果该网站提供支持的文件，请在那里下载并使用“打开已下载文件”。" },  // impl-TSS
            { "This opens a Google search restricted to ", "这会打开一个仅限于 " },  // impl-TSS
            { ". It is a route to inspect that site's pages, not a verified music file. Import-checked results appear separately when available.", " 的 Google 搜索。这是一条查看该网站页面的路径，不是已验证的音乐文件。已检查导入的结果会在可用时另外出现。" },  // impl-TSS
            { "Arrangement listed by Musicnotes: ", "Musicnotes 列出的编配：" },  // impl-TSS
            { " result", " 的搜索结果" },  // impl-TSS
            { " download route", " 下载路径" },  // impl-TSS

            { "{0} of {1} commands and contextual keys shown.", "已显示 {0} / {1} 条命令与上下文键。" },  // R3R-02
            { "SpeakTab - User guide", "SpeakTab - 用户指南" },  // R3R-07
            { "SpeakTab - Keyboard shortcuts", "SpeakTab - 键盘快捷键" },  // R3R-07
            { "User guide text", "用户指南文本" },  // R3R-07
            { "Keyboard shortcuts text", "键盘快捷键文本" },  // R3R-07
            { "Read the chord and lyric lines with text navigation.", "用文本导航阅读和弦与歌词行。" },  // R3R-09
            // ---- Round 4 (PracticeGuideForm P group + RM-01 + ModelRoutingDescription) ----
            { "AI teacher: live voice. F8 starts; F9 stops.", "AI 教师：实时语音。按 F8 启动；按 F9 停止。" },  // R4-P
            { "the answer provider's selected model", "答复提供方所选的模型" },  // R4-P
            { "ChatGPT: ", "ChatGPT：" },  // R4-P
            { "Windows voice on.", "Windows 语音已开。" },  // R4-P
            { "Written replies.", "纯文字答复。" },  // R4-P
            { "F8 starts the live teacher; F9 stops. Live teacher: ", "按 F8 启动实时教师；按 F9 停止。实时教师：" },  // R4-P
            { " using your OpenAI teacher API access key. The answer-model selection does not change the live teacher.", " 使用你的 OpenAI 教师 API 访问密钥。答复模型的选择不会改变实时教师。" },  // R4-P
            { "F8 records a regular question; F9 stops. Answers: ", "按 F8 录制一个常规问题；按 F9 停止。答复：" },  // R4-P
            { ". Speech: ", "。语音：" },  // R4-P
            { "Windows voice, no voice API charge.", "Windows 语音，不产生语音 API 费用。" },  // R4-P
            { "gpt-4o-mini-tts using your OpenAI teacher API access key.", "gpt-4o-mini-tts，使用你的 OpenAI 教师 API 访问密钥。" },  // R4-P
            { "Live AI teacher (gpt-realtime-1.5, API voice)", "实时 AI 教师（gpt-realtime-1.5，API 语音）" },  // R4-P
            { "Windows default microphone", "Windows 默认麦克风" },  // R4-P
            { "Microphone off. F8 starts conversation. AI voice uses separate API credits; Windows voice does not.", "麦克风已关闭。按 F8 开始对话。AI 语音使用单独的 API 点数；Windows 语音不使用。" },  // R4-P
            { "AI teacher uses spoken replies. F9 ends the teacher and microphone.", "AI 教师使用语音答复。按 F9 结束教师与麦克风。" },  // R4-P
            { "ChatGPT speech silenced. Teacher and microphone unchanged.", "ChatGPT 语音已静音。教师与麦克风不变。" },  // R4-P
            { "ChatGPT speech resumed. Teacher and microphone unchanged.", "ChatGPT 语音已恢复。教师与麦克风不变。" },  // R4-P
            { "Spoken answers on. Choice saved.", "朗读答案已开。选择已保存。" },  // R4-P
            { "Screen reader only. Spoken answers off. Choice saved; microphone state unchanged. F6 reads the answer.", "仅读屏软件。朗读答案已关。选择已保存；麦克风状态不变。按 F6 读答案。" },  // R4-P
            { "Reply choice changed for this session, but could not save it: ", "本次会话的答复选择已更改，但无法保存：" },  // R4-P
            { "ChatGPT speech choice saved.", "ChatGPT 语音选择已保存。" },  // R4-P
            { "Voice setup saved. AI voice requires API credit separately from ChatGPT.", "语音设置已保存。AI 语音需另外使用 API 点数，与 ChatGPT 分开。" },  // R4-P
            { "ChatGPT dictation receives sound. Speak a question, then pause. Stop ChatGPT ends dictation.", "ChatGPT 听写收到声音。请说一个问题，然后停顿。停止 ChatGPT 结束听写。" },  // R4-P
            { "ChatGPT dictation is listening; no sound detected yet. Speak when ready, or choose Stop ChatGPT.", "ChatGPT 听写正在监听；尚未检测到声音。准备好就说话，或选择“停止 ChatGPT”。" },  // R4-P
            { "Microphone receives sound. Speak a question, then pause. F8 sends; F9 cancels.", "麦克风收到声音。请说一个问题，然后停顿。按 F8 发送；按 F9 取消。" },  // R4-P
            { "Listening; no sound detected yet. This does not mean your microphone is missing. Speak when ready. F9 stops.", "正在监听；尚未检测到声音。这并不表示你的麦克风缺失。准备好就说话。按 F9 停止。" },  // R4-P
            { "AI teacher setup could not be saved: ", "AI 教师设置无法保存：" },  // R4-P
            { "Live lesson is active. F9 stops it before changing voice settings.", "实时课程正在进行。更改语音设置前请先按 F9 停止。" },  // R4-P
            { "Spoken onboarding is waiting for the teacher connection. F9 cancels the connection.", "语音引导正在等待教师连接。按 F9 取消连接。" },  // R4-P
            { "Spoken onboarding requested from the connected teacher. Wait for the next question; F9 ends the lesson.", "已向已连接的教师请求语音引导。请等待下一个问题；按 F9 结束课程。" },  // R4-P
            { "Live teacher connected for spoken onboarding. Wait for the first question; F9 ends the lesson.", "实时教师已连接，开始语音引导。请等待第一个问题；按 F9 结束课程。" },  // R4-P
            { "Teacher off. The Voice control is unchanged.", "教师已关闭。语音控制不变。" },  // R4-P
            { "Unknown teacher command. No change.", "未知的教师命令。没有更改。" },  // R4-P
            { "Live teacher is already connecting.", "实时教师正在连接。" },  // R4-P
            { "Live teacher is already active.", "实时教师已在运行。" },  // R4-P
            { "Stop the current regular answer or recording with F9 before starting the live teacher.", "请先按 F9 停止当前的常规回答或录音，再启动实时教师。" },  // R4-P
            { "Choose Live AI teacher and turn off Use Windows voice in Voice settings first. No mode changed.", "请先选择“实时 AI 教师”，并在语音设置中关闭“使用 Windows 语音”。模式未更改。" },  // R4-P
            { "Set up your voice API key in Voice settings first. The Voice control needs no key.", "请先在语音设置中设置语音 API 密钥。语音控制不需要密钥。" },  // R4-P
            { "Teacher on. Speak naturally.", "教师已开启。请自然说话。" },  // R4-P
            { "Live lesson is active or connecting. Press F9 before testing voice.", "实时课程正在进行或连接中。测试语音前请先按 F9。" },  // R4-P
            { "Voice test not started. Another task is running. ", "语音测试未开始。另一项任务正在运行。" },  // R4-P
            { "Choose Stop ChatGPT to end it, then Test voice again.", "请选择“停止 ChatGPT”结束它，然后再次测试语音。" },  // R4-P
            { "Press F9 to stop it, then Test voice again.", "请按 F9 停止它，然后再次测试语音。" },  // R4-P
            { "Testing voice...", "正在测试语音…" },  // R4-P
            { "Testing Windows voice. No API key is being checked. ", "正在测试 Windows 语音。不检查 API 密钥。" },  // R4-P
            { "Choose Stop ChatGPT to cancel.", "请选择“停止 ChatGPT”取消。" },  // R4-P
            { "F9 cancels.", "按 F9 取消。" },  // R4-P
            { "Testing AI voice. Contacting voice service; this can take up to 30 seconds. F9 cancels.", "正在测试 AI 语音。正在联系语音服务；最多可能需要 30 秒。按 F9 取消。" },  // R4-P
            { "Windows voice test finished. The API key was not tested. Uncheck Windows voice to test AI voice.", "Windows 语音测试完成。未测试 API 密钥。取消勾选 Windows 语音以测试 AI 语音。" },  // R4-P
            { "AI voice test finished. The service returned playable audio. If you heard nothing, check Windows volume and your selected speakers or headset.", "AI 语音测试完成。服务返回了可播放的音频。如果你什么都没听到，请检查 Windows 音量以及所选的扬声器或耳机。" },  // R4-P
            { "Voice test cancelled. Press Test voice to try again.", "语音测试已取消。请按“测试语音”重试。" },  // R4-P
            { "Voice test failed. ", "语音测试失败。" },  // R4-P
            { "Another task is running. F9 stops it before testing.", "另一项任务正在运行。测试前请按 F9 停止它。" },  // R4-P
            { "Testing live voice...", "正在测试实时语音…" },  // R4-P
            { "Testing live teacher voice. Microphone stays off. F9 cancels.", "正在测试实时教师语音。麦克风保持关闭。按 F9 取消。" },  // R4-P
            { "Live voice test finished. Speech began ", "实时语音测试完成。语音在请求后" },  // R4-P
            { " seconds after the request. Microphone remained off. F8 starts a live lesson.", "秒开始。麦克风保持关闭。按 F8 开始实时课程。" },  // R4-P
            { "Live voice test cancelled. Microphone off.", "实时语音测试已取消。麦克风已关闭。" },  // R4-P
            { "Live voice test timed out. Microphone off. Try again or use Windows voice.", "实时语音测试超时。麦克风已关闭。请重试或使用 Windows 语音。" },  // R4-P
            { "Live voice test failed: ", "实时语音测试失败：" },  // R4-P
            { " Microphone off.", " 麦克风已关闭。" },  // R4-P
            { "Live teacher is connecting. F9 cancels.", "实时教师正在连接。按 F9 取消。" },  // R4-P
            { "AI teacher is already listening continuously. Speak naturally; F9 stops.", "AI 教师已在持续监听。请自然说话；按 F9 停止。" },  // R4-P
            { "ChatGPT dictation is listening. Say your question and pause; Stop ChatGPT ends dictation.", "ChatGPT 听写正在监听。请说你的问题然后停顿；停止 ChatGPT 结束听写。" },  // R4-P
            { "Listening. Say your question and pause; F9 stops.", "正在监听。请说你的问题然后停顿；按 F9 停止。" },  // R4-P
            { "Microphone off. Recognizing your question.", "麦克风已关闭。正在识别你的问题。" },  // R4-P
            { " Recording reached 60 seconds. Check the words, then press Ask.", " 录音已达 60 秒。请检查文字，然后按“发送”。" },  // R4-P
            { "Stopped. Microphone off.", "已停止。麦克风已关闭。" },  // R4-P
            { "Could not recognize speech. ", "无法识别语音。" },  // R4-P
            { " You can type the question.", " 你可以输入问题。" },  // R4-P
            { "Start AI teacher with F8 before sending it a written message.", "向 AI 教师发送书面消息前，请先按 F8 启动 AI 教师。" },  // R4-P
            { "Live teacher is connecting. Please wait, or F9 cancels.", "实时教师正在连接。请稍候，或按 F9 取消。" },  // R4-P
            { "Sending typed message to AI teacher. Please wait.", "正在向 AI 教师发送输入的消息。请稍候。" },  // R4-P
            { "Live lesson stopped: ", "实时课程已停止：" },  // R4-P
            { "Asking ChatGPT. Please wait.", "正在询问 ChatGPT。请稍候。" },  // R4-P
            { "Asking. Microphone off. ", "正在询问。麦克风已关闭。" },  // R4-P
            { "Answer ready. You can ask a follow-up.", "答案已就绪。你可以继续追问。" },  // R4-P
            { " Add a voice API key to hear it.", " 添加语音 API 密钥即可听到它。" },  // R4-P
            { "Stopped. Microphone off. Any completed answer remains above.", "已停止。麦克风已关闭。已完成的答案仍在上方。" },  // R4-P
            { "Could not finish. ", "无法完成。" },  // R4-P
            { " Conversation stopped; the answer remains readable.", " 对话已停止；答案仍可阅读。" },  // R4-P
            { "Voice stopped.", "语音已停止。" },  // R4-P
            { " The answer is still readable above.", " 答案仍可在上方阅读。" },  // R4-P
            { "Speaking the written ChatGPT answer with Windows voice. Stop ChatGPT stops it. Microphone off.", "正在用 Windows 语音朗读 ChatGPT 的书面答案。停止 ChatGPT 可停止朗读。麦克风已关闭。" },  // R4-P
            { "Speaking with Windows voice. F9 stops it. Microphone off.", "正在用 Windows 语音朗读。按 F9 停止。麦克风已关闭。" },  // R4-P
            { "Finished speaking. Ready for your next question.", "朗读完成。请问下一个问题。" },  // R4-P
            { "Preparing AI voice. If delayed, Windows voice will read the answer. F9 stops.", "正在准备 AI 语音。如果延迟，Windows 语音将朗读答案。按 F9 停止。" },  // R4-P
            { "AI voice took too long.", "AI 语音耗时过长。" },  // R4-P
            { "AI voice unavailable: ", "AI 语音不可用：" },  // R4-P
            { " Reading with Windows voice instead. F9 stops.", " 改用 Windows 语音朗读。按 F9 停止。" },  // R4-P
            { " Answer read with Windows voice. Ready for your next question.", " 答案已用 Windows 语音读出。请问下一个问题。" },  // R4-P
            { "Speaking. F9 stops playback. Microphone off.", "正在朗读。按 F9 停止播放。麦克风已关闭。" },  // R4-P
            { "Microphone stopped.", "麦克风已停止。" },  // R4-P
            { "Stopped.", "已停止。" },  // R4-P
            { "The selected microphone is no longer available. Choose the connected microphone in Voice settings, then F8 retries.", "所选麦克风已不可用。请在语音设置中选择已连接的麦克风，然后按 F8 重试。" },  // R4-P
            { "\r\nReference lookup:\r\n", "\r\n参考查找：\r\n" },  // R4-P
            { "Lesson memory could not start: ", "课程记忆无法开始：" },  // R4-P
            { "Lesson memory could not save: ", "课程记忆无法保存：" },  // R4-P
            { "Live lesson ended. Microphone off. F8 starts another lesson.", "实时课程已结束。麦克风已关闭。按 F8 开始另一节课。" },  // R4-P
            { "Live lesson stopped. ", "实时课程已停止。" },  // R4-P
            { " Microphone off. F8 retries; Windows voice remains available in Voice settings.", " 麦克风已关闭。按 F8 重试；Windows 语音在语音设置中仍可用。" },  // R4-P
            { "AI teacher listening continuously (F9 stops)", "AI 教师持续监听中（按 F9 停止）" },  // R4-P
            { "Live lesson cancelled. Microphone off.", "实时课程已取消。麦克风已关闭。" },  // R4-P
            { "Could not start live lesson. ", "无法启动实时课程。" },  // R4-P
            { "A reference file is already being read. F9 cancels.", "参考文件正在读取。按 F9 取消。" },  // R4-P
            { "Reference loading cancelled. Current song unchanged.", "参考文件加载已取消。当前歌曲不变。" },  // R4-P
            { "Could not attach reference: ", "无法附加参考文件：" },  // R4-P
            { "Could not remember voice key: ", "无法记住语音密钥：" },  // R4-P
            { "Windows English speech recognition is not installed. Use the typed question field; Windows speech recognition must be installed for microphone questions.", "未安装 Windows 英语语音识别。请使用输入问题框；麦克风提问需要安装 Windows 语音识别。" },  // R4-P
            { "Repeated microphone input ignored. Ask your next question.", "重复的麦克风输入已忽略。请问下一个问题。" },  // R4-P
            { "Say a complete question, then pause.", "请说一个完整的问题，然后停顿。" },  // R4-P
            { "Speech detected; waiting for words. Pause at the end of your question.", "检测到语音；正在等待文字。请在问题末尾停顿。" },  // R4-P
            { "I heard sound but could not recognize the words. Try again, or focus the question box with F5 and type.", "我听到了声音，但无法识别文字。请重试，或按 F5 聚焦问题框并输入。" },  // R4-P
            { "Microphone listening ended. Choose Start conversation to restart.", "麦克风监听已结束。请选择“开始对话”重新开始。" },  // R4-P
            { "Microphone recognition stopped: ", "麦克风识别已停止：" },  // R4-P
            { "ChatGPT dictation is listening. Pause to send. Stop ChatGPT ends dictation.", "ChatGPT 听写正在监听。停顿即发送。停止 ChatGPT 结束听写。" },  // R4-P
            { "Listening. Ask any question or follow up on the last answer. Pause when finished. F9 ends conversation; microphone pauses while the guide answers.", "正在监听。可以问任何问题或追问上一个答案。说完请停顿。按 F9 结束对话；指南回答时麦克风会暂停。" },  // R4-P
            { "Could not start conversation: ", "无法开始对话：" },  // R4-P
            { " Start dictation explicitly to begin. Stop ChatGPT ends written question dictation. F9 stops the separate AI teacher. Voice control is separate.", " 要开始，请明确启动听写。停止 ChatGPT 结束书面问题听写。按 F9 停止单独的 AI 教师。语音控制是独立的。" },  // R4-P

            // ---- Note reading (Measure/beat and string/fret templates) ----
            { "Measure {0}, beat {1}", "第{0}小节，第{1}拍" },
            { "Measure {0}", "第{0}小节" },
            { "Beat {0}", "第{0}拍" },
            { "Measure {0}, beat {1}: ", "第{0}小节，第{1}拍：" },
            { "Measure {0}, beat {1}. ", "第{0}小节，第{1}拍。" },
            { "Bar {0}, beat {1}: ", "第{0}小节第{1}拍：" },
            { "String {0}, fret {1}", "{0}弦，{1}品" },
            { "String {0}, muted", "{0}弦，闷音" },
            { "String {0}: no pitched note is supplied at this position.", "{0}弦：此位置没有提供的音高。" },
            { "String {0}: {1}, open.", "{0}弦{1}，空弦。" },
            { "String {0}: {1}, fret {2}.", "{0}弦{1}，{2}品。" },
            { "No later written or inferred chord change.", "没有更晚的书面或推断的和弦变化。" },
            { "No earlier written or inferred chord change.", "没有更早的书面或推断的和弦变化。" },
            { "Rest.", "休止。" },
            { " Ctrl+S saves the project. F11 repeats this help.", " 按 Ctrl+S 保存工程。按 F11 重复此帮助。" },  // fix4
            { " page. ", "页。" },  // fix4
            { "Account and model settings are under Settings > ChatGPT, Claude and Gemini.", "帐户与模型设置在“设置 > ChatGPT、Claude 和 Gemini”下。" },  // fix4
            { "Alt+C opens this menu.", "按 Alt+C 打开此菜单。" },  // fix4
            { "Alt+W brings the same open composition to the front without starting a new score.", "按 Alt+W 把同一份已打开的作曲带到前台，不新建乐谱。" },  // fix4
            { "Applied score reading is first in the Tab order. Ctrl+Alt+G focuses it. Left and Right Arrow move through written positions; Up and Down Arrow choose simultaneous notes or staves; Ctrl+Page Up and Ctrl+Page Down move by measure. Enter edits the selected event. Ctrl+G chooses a measure. Ctrl+Shift+T opens Time and key signature. Tab twice from Applied score reading reaches Score tools. Ctrl+E opens note entry.", "已应用乐谱朗读在 Tab 顺序里排在第一位。按 Ctrl+Alt+G 聚焦它。左与右方向键在书面位置之间移动；上与下方向键选择同时出现的音符或谱表；Ctrl+Page Up 与 Ctrl+Page Down 按小节移动。按 Enter 编辑所选事件。Ctrl+G 选择小节。Ctrl+Shift+T 打开“拍号与调号”。从“已应用乐谱朗读”按两次 Tab 到达“乐谱工具”。Ctrl+E 打开音符输入。" },  // fix4
            { "At least one part must be checked for OK.", "至少勾选一个声部才能按“确定”。" },  // fix4
            { "Choose Do, Re, Mi or C, D, E for note names in descriptions.", "为描述中的音名选择 Do、Re、Mi 或 C、D、E。" },  // fix4
            { "Choose English or Italian controls and music reading.", "选择英文或意大利文控件与音乐读谱。" },  // fix4
            { "Choose Off, Use written major key, or an explicit major tonic for Nashville numbers in this reading.", "为本次读谱的纳什维尔数字谱选择“关”、“使用书面大调调号”或一个明确的大调主音。" },  // fix4
            { "Choose a MIDI input, select an action, then press Learn selected action and the pedal.", "选择 MIDI 输入并选定动作，然后按“学习所选动作”并踩下踏板。" },  // fix4
            { "Choose an available model for the selected ChatGPT, Claude or Gemini written-question service.", "为所选 ChatGPT、Claude 或 Gemini 文字提问服务选择可用模型。" },  // fix4
            { "Choose one and press Enter.", "选择一项并按 Enter。" },  // fix4
            { "Choose parts first with Settings > Playback and practice > Playback parts (Alt+S, then P, then L), then confirm OK; if no mix has been chosen, the chooser opens first and Play checked parts confirms it.", "先在“设置 > 播放与练习 > 播放声部”（Alt+S，然后按 P，再按 L）选声部并确认“确定”；若尚未选择混音，先打开选择器，再由“播放勾选的声部”确认。" },  // fix4
            { "Choose the instruments for a checked-parts mix.", "为勾选声部的混音选择乐器。" },  // fix4
            { "Choose whether SpeakTab reads written ChatGPT, Claude or Gemini replies aloud.", "选择 SpeakTab 是否朗读 ChatGPT、Claude 或 Gemini 的文字回复。" },  // fix4
            { "Chord candidates from notes: {0} (not printed)", "根据音符推断的候选和弦：{0}（未印出）" },  // fix4
            { "Chord candidates from notes: {0}. The tab does not name one.", "根据音符推断的候选和弦：{0}。六线谱未给出和弦名。" },  // fix4
            { "Chord change to {0}", "和弦改为{0}" },  // fix4
            { "Chord: not identified from the parsed notes in this measure. No chord name is attached to this tab reading.", "和弦：根据本小节解析出的音符，未能确定和弦名。此六线谱读谱未附和弦名。" },  // fix4
            { "Connect ChatGPT or choose Claude or Gemini in the question window, choose a written-answer model, and set written-answer speech or dictation preferences.", "在提问窗口连接 ChatGPT，或选择 Claude 或 Gemini，选择书面回答模型，并设置书面回答朗读或听写偏好。" },  // fix4
            { "Ctrl+Alt+C does the same.", "Ctrl+Alt+C 作用相同。" },  // fix4
            { "Ctrl+Alt+F opens it directly.", "Ctrl+Alt+F 直接打开它。" },  // fix4
            { "Ctrl+Alt+F7 opens this setting directly.", "Ctrl+Alt+F7 直接打开此设置。" },  // fix4
            { "Ctrl+Alt+J in the question window changes service; Ctrl+Alt+M focuses its model list.", "在提问窗口按 Ctrl+Alt+J 切换服务；按 Ctrl+Alt+M 聚焦模型列表。" },  // fix4
            { "Ctrl+Alt+J opens the question window and chooses the answer service.", "Ctrl+Alt+J 打开提问窗口并选择回答服务。" },  // fix4
            { "Ctrl+E opens note selection. Ctrl+D focuses local music description; Tab once from Describe reaches Applied score reading on this page. Left and Right Arrow move through written positions; Ctrl+Page Up and Ctrl+Page Down move by measure. Ctrl+Alt+G opens the editable Score-page list. Ctrl+Enter previews the description and Ctrl+Shift+Enter applies it. From Describe, Shift+Tab reaches Starting position and options; Space opens the measure, beat, staff, rhythm line and default duration controls. Optional ChatGPT starts only with Alt+I.", "Ctrl+E 打开音符选择。Ctrl+D 聚焦本地音乐描述；从“描述”按一次 Tab 到达本页的“已应用乐谱朗读”。左与右方向键在书面位置之间移动；Ctrl+Page Up 与 Ctrl+Page Down 按小节移动。Ctrl+Alt+G 打开可编辑的“乐谱”页列表。Ctrl+Enter 预览描述，Ctrl+Shift+Enter 应用它。从“描述”按 Shift+Tab 到达“起始位置与选项”；按空格键打开小节、拍、谱表、节奏线与默认时值控件。可选的 ChatGPT 只在按 Alt+I 时启动。" },  // fix4
            { "Ctrl+P pauses or resumes an active mix.", "Ctrl+P 暂停或恢复当前混音。" },  // fix4
            { "Ctrl+Shift+Down moves to the next beat across all supplied staves.", "Ctrl+Shift+Down 移到下一个拍，跨越所有提供的谱表。" },  // fix4
            { "Ctrl+Shift+M plays it; Ctrl+P plays the reading part or pauses and resumes an active mix.", "Ctrl+Shift+M 播放它；Ctrl+P 播放读谱声部，或暂停或恢复当前混音。" },  // fix4
            { "Ctrl+Shift+Up moves to the previous beat across all supplied staves.", "Ctrl+Shift+Up 移到上一个拍，跨越所有提供的谱表。" },  // fix4
            { "Ctrl+T chooses the part you read.", "Ctrl+T 选择你要读的声部。" },  // fix4
            { "Default shortcut: Ctrl+P.", "默认快捷键：Ctrl+P。" },  // fix4
            { "Default shortcut: Ctrl+Shift+M; if customized, use the shortcut shown with this action.", "默认快捷键：Ctrl+Shift+M；若已自定义，用此操作旁显示的快捷键。" },  // fix4
            { "Enter opens a highlighted Settings group; Reading then selects Pitch-only reading.", "按 Enter 打开高亮的设置分组；在“阅读”里接着选“仅读音高”。" },  // fix4
            { "Escape cancels the chooser in one step.", "按 Esc 一步取消选择器。" },  // fix4
            { "F5 focuses the question and F6 reads the answer.", "F5 聚焦提问，F6 读回答。" },  // fix4
            { "F6 focuses the answer so you can read it with your screen reader or Braille display.", "按 F6 聚焦回答，可用读屏软件或盲文显示器阅读。" },  // fix4
            { "Help > Find a command is Alt+H, then F, or Ctrl+Alt+P.", "“帮助 > 查找命令”是 Alt+H 然后按 F，或 Ctrl+Alt+P。" },  // fix4
            { "Help and tutorials remain in English in this preview.", "在此预览版中，帮助与教程仍为英文。" },  // fix4
            { "If none is found, your place stays the same.", "若未找到，你的位置保持不变。" },  // fix4
            { "Inferred chord {0} (not printed)", "推断和弦{0}（未印出）" },  // fix4
            { "Inferred chord: {0}. The tab does not print this name.", "推断和弦：{0}。六线谱未印出此和弦名。" },  // fix4
            { "Keyboard shortcuts stay available.", "键盘快捷键仍可使用。" },  // fix4
            { "Match copied chord changes to a timed six-string Guitar Pro score.", "把复制的和弦变化匹配到一份带时序的六弦 Guitar Pro 乐谱。" },  // fix4
            { "Move one beat across every supplied staff, even while Left and Right follow one selected staff.", "一次移动一拍，跨越每一个提供的谱表，即使左/右方向键只跟随一个选中的谱表。" },  // fix4
            { "OK saves the mix without playing.", "按“确定”保存混音，不播放。" },  // fix4
            { "Open a list of next or previous bends, slides, trills, vibrato and dynamics.", "打开下一个或上一个推弦、滑音、颤音、揉弦与力度的列表。" },  // fix4
            { "Open practice demo is a separate File action.", "打开练习演示是“文件”菜单中单独的操作。" },  // fix4
            { "Open the same reference file picker as File > Manage reference file > Add reference file.", "打开与“文件 > 管理参考文件 > 添加参考文件”相同的参考文件选择器。" },  // fix4
            { "Open written questions with ChatGPT, Claude or Gemini, read answers and control their audio.", "打开 ChatGPT、Claude 或 Gemini 的文字提问，阅读回答并控制其音频。" },  // fix4
            { "Optional ChatGPT conversation. F6 reads its latest question or reply; F5 focuses your reply. Ctrl+D returns to local music description.", "可选的 ChatGPT 对话。F6 读它最新的问题或回复；F5 聚焦你的回复。Ctrl+D 回到本地音乐描述。" },  // fix4
            { "Play the checked mix immediately.", "立即播放勾选的混音。" },  // fix4
            { "Play the reading part, or all channels in MIDI.", "播放读谱声部，或播放 MIDI 的全部通道。" },  // fix4
            { "Possible change to {0} (inferred from notes)", "可能改为{0}（根据音符推断）" },  // fix4
            { "Possible chord {0} from the score notes, not printed.", "可能和弦{0}，根据乐谱音符推断，未印出。" },  // fix4
            { "Printed chord names remain beside the numbers.", "印刷和弦名保留在数字旁边。" },  // fix4
            { "Printed chord {0}", "书面和弦{0}" },  // fix4
            { "Read the applied score here, or press Ctrl+Alt+Enter for Reader. Ctrl+Alt+G returns to applied notes.", "在这里读已应用的乐谱，或按 Ctrl+Alt+Enter 打开读谱器。Ctrl+Alt+G 回到已应用的音符。" },  // fix4
            { "Read the current selected answer service status.", "阅读当前所选回答服务的状态。" },  // fix4
            { "Read the proposed change. Ctrl+Shift+Enter applies it. Tab to Discard proposal and press Space to cancel.", "读出提议的更改。Ctrl+Shift+Enter 应用它。按 Tab 到“丢弃提议”，按空格键取消。" },  // fix4
            { "Read with text navigation keys in NVDA, JAWS, or another screen reader.", "用 NVDA、JAWS 或其他读屏软件的文本导航键阅读。" },  // fix4
            { "Reload models for the selected ChatGPT account, Claude API key or Gemini API key in the written-question window.", "在文字提问窗口中，为所选 ChatGPT 帐户、Claude API 密钥或 Gemini API 密钥重新加载模型。" },  // fix4
            { "Right Arrow on the first-level Settings list opens Help, the next top-level menu.", "在第一级设置列表上按右方向键打开“帮助”，即下一个顶级菜单。" },  // fix4
            { "Save to enable or disable pedal control.", "保存以启用或禁用踏板控制。" },  // fix4
            { "Score", "乐谱" },  // fix4
            { "Search song tabs or notation separately, or import a tab from its web address.", "分开搜索歌曲谱或记谱，或从网址导入谱。" },  // fix4
            { "Shift+F11 opens the latest reader status message as selectable text.", "Shift+F11 以可选文本打开最新读谱状态消息。" },  // fix4
            { "SpeakTab searches the selected structured part, wrapping at its end.", "SpeakTab 在所选结构化声部中搜索，到末尾会绕回开头。" },  // fix4
            { "String {0}, open", "{0}弦空弦" },  // fix4
            { "Tab reaches All parts, Other parts, Solo highlighted part, Mute highlighted part, Clear all, OK and Cancel; press Space on a named button.", "按 Tab 可到“全部声部”、“其他声部”、“独奏高亮声部”、“静音高亮声部”、“全部清除”、“确定”与“取消”；在具名按钮上按空格。" },  // fix4
            { "The Open Composer tab appears while a composition is open.", "打开作曲期间会出现“打开作曲”标签页。" },  // fix4
            { "The in-app repair window has its own model choice.", "应用内修复窗口有自己的模型选择。" },  // fix4
            { "The new language takes effect next time SpeakTab opens.", "新语言在下次打开 SpeakTab 时生效。" },  // fix4
            { "This does not attach a reference file.", "这不会附加参考文件。" },  // fix4
            { "This does not send a question or change the AI teacher.", "这不会发送提问，也不会更改 AI 教师。" },  // fix4
            { "This is independent of interface language.", "这与界面语言无关。" },  // fix4
            { "This keeps the selected staff for Left and Right.", "这会为左/右方向键保留选中的谱表。" },  // fix4
            { "Use Up or Down Arrow to highlight a part and Space to check it.", "用上/下方向键高亮一个声部，用空格勾选它。" },  // fix4
            { "Use a chosen tonic when the source has no written major key.", "源文件没有书面大调调号时，使用选定的主音。" },  // fix4
            { "While a checked-parts mix is playing, pause or resume it.", "播放勾选声部混音时，暂停或恢复它。" },  // fix4
            { "Written questions and score repair with ChatGPT, Claude or Gemini.", "用 ChatGPT、Claude 或 Gemini 进行文字提问与乐谱修复。" },  // fix4
            { "\\r\\n\\r\\nThe score file was not changed. Press Ctrl+S for File > Save file to save or update this reading as Text.", "\\r\\n\\r\\n乐谱文件未更改。按 Ctrl+S 用“文件 > 保存文件”将此读谱保存或更新为文本。" },  // 1.0.91
            { " Settings unchanged.", " 设置未更改。" },  // 1.0.91
            { " Try Clear loop again when the saved reading is available.", " 已保存读谱可用时再试清除循环。" },  // 1.0.91
            { " percent. For a steady loop, set Steady loop playback speed. For increases, check the box and set Starting speed, target, step and repetitions. At target the loop keeps repeating.", "%。固定速度循环请设置“固定循环播放速度”；自动加速请勾选复选框并设置起始速度、目标、步进与遍数。达目标后循环继续。" },  // 1.0.91
            { "Save project...", "保存项目..." },  // 1.0.91
            { "Save as... (X)", "另存为..." },  // 1.0.91
            { "Save file", "保存文件" },  // 1.0.91
            { "Answer service:", "答题服务：" },
            { "Answer service: ChatGPT, Claude, or Gemini, Control Alt J in this window", "答题服务：ChatGPT、Claude 或 Gemini，本窗口内按 Ctrl+Alt+J" },
            { "ChatGPT account", "ChatGPT 账号" },
            { "Gemini API key", "Gemini API 密钥" },
            { "Review before adding to score", "加入乐谱前先检查" },
            { "Enter notes", "输入音符" },
            { "Apply reviewed changes", "应用已检查的更改" },
            { "How to compose", "如何作曲" },
            { "Composing reference — note entry", "作曲参考——音符输入" },
            { "Composing reference — Piano", "作曲参考——钢琴" },
            { "Claude: ", "Claude：" },
            { "Gemini: ", "Gemini：" },
            { "Choose the starting folder for new Text saves. When a reading is open, File > Save file (Ctrl+S) can use another folder. Use Ctrl+O to reopen a saved Text reading from wherever you saved it.", "选择新 Text 保存的起始文件夹。读谱打开时，文件 > 保存文件（Ctrl+S）可使用另一文件夹。用 Ctrl+O 从你保存的位置重新打开已保存的 Text 读谱。" },
            { "Choose previous staff or simultaneous row", "选择上一谱表或同时行" },
            { "Choose next staff or simultaneous row", "选择下一谱表或同时行" },
            { "After Ctrl+2 focuses the score, follows the staff chosen with Up or Down in a multi-staff score. Without a staff choice, Left and Right move in time across all supplied staves. Text fields keep normal caret movement.", "Ctrl+2 聚焦乐谱后，在多谱表乐谱中跟随用上或下选择的谱表。没有谱表选择时，左与右在所有提供的谱表上按时间移动。文本字段保持正常光标移动。" },
            { "In a score with two or more supplied staves, chooses the previous staff at this same beat. Otherwise moves through simultaneous notes or strings.", "在有两个或更多提供谱表的乐谱中，选择同一拍的上一谱表。否则在同时音符或弦之间移动。" },
            { "In a score with two or more supplied staves, chooses the next staff at this same beat. Otherwise moves through simultaneous notes or strings.", "在有两个或更多提供谱表的乐谱中，选择同一拍的下一谱表。否则在同时音符或弦之间移动。" },
            { "SpeakTab - How to find usable guitar tabs", "SpeakTab - 如何找到可用的吉他谱" },
            { "How to find usable tabs text", "如何找到可用的谱文本" },
            { "Read applied score", "阅读已应用乐谱" },
            { "A chord cannot use the same string twice.", "和弦不能两次使用同一根弦。" },
            { "A chord tie follows the completed chord and ties at least two shared pitches.", "和弦连音跟随完整和弦并连接至少两个共享音高。" },
            { "A chord tie needs at least two of the same pitches in the next chord.", "和弦连音需要在下一和弦中至少有两个相同音高。" },
            { "A converging slur needs a second phrase at the next note.", "收束连音线需要在下一音符处有第二乐句。" },
            { "A full harp diagram needs three pedal cells, dots 123, four more pedal cells and dot 3.", "完整竖琴图需要三个踏板格、点 123、再四个踏板格与点 3。" },
            { "A full-measure in-accord needs music on both sides and starts at beat 1 of a complete measure.", "全小节 in-accord 需要两侧都有音乐并从完整小节的第 1 拍开始。" },
            { "A hammer-on, pull-off or linked slide needs one ordinary supplied string and fret.", "击弦、勾弦或连接滑音需要一个普通提供的弦与品。" },
            { "A harmonic needs an explicit string, base fret and touching fret.", "泛音需要明确的弦、基础品与触弦品。" },
            { "A harmonic needs its touching fret: for example string 1 fret 0 natural harmonic touch fret 12. A harmonic without natural or artificial and its node cannot be guessed.", "泛音需要其触弦品：例如 string 1 fret 0 natural harmonic touch fret 12。没有 natural 或 artificial 及其节点的泛音无法猜测。" },
            { "A measure division needs room for a following section.", "小节划分需要为后续段落留出空间。" },
            { "A note or gap cannot be notated exactly at this subdivision. Choose a supported beat subdivision.", "音符或间隔无法在此细分处确切记谱。选择受支持的拍细分。" },
            { "A part entry is empty.", "声部条目为空。" },
            { "A phrase of more than four notes needs a long slur sign.", "超过四个音符的乐句需要长连音线符号。" },
            { "A pickup must be shorter than the first full measure.", "弱起必须短于第一个完整小节。" },
            { "A pitch or lyric entry is empty.", "音高或歌词条目为空。" },
            { "A proposal needs 1–2,000 explicit changes.", "提议需要 1–2,000 个明确更改。" },
            { "A repeat has an unsupported direction.", "反复有不受支持的方向。" },
            { "A rest cannot also contain pitches.", "休止不能同时包含音高。" },
            { "A rest has no pitches; a note or chord needs 1–12 pitches.", "休止没有音高；音符或和弦需要 1–12 个音高。" },
            { "A score can have up to 2,000 expression ranges.", "乐谱最多可有 2,000 个表现记号范围。" },
            { "A score needs between 1 and 16 parts.", "乐谱需要 1 到 16 个声部。" },
            { "A short slur must connect consecutive notes.", "短连音线必须连接连续音符。" },
            { "A short slur needs a following note or chord in the same voice.", "短连音线需要在同一节奏线中有后续音符或和弦。" },
            { "A supplied fret also needs a string.", "提供的品还需要弦。" },
            { "A tempo change is outside the editable measure-start tempo range.", "速度更改在可编辑的小节起始速度范围之外。" },
            { "A tie needs notes with explicit MusicXML durations.", "连音需要带明确 MusicXML 时值的音符。" },
            { "A tie needs one matching pitch directly after this note on the same staff, rhythm line and string.", "连音需要在同一谱表、节奏线与弦上紧随此音符的一个匹配音高。" },
            { "A voice moves outside the current measure.", "节奏线移出当前小节。" },
            { "Add at least two vocal parts, or choose an SATB or Barbershop template, then enter and apply their notes and source lyrics.", "添加至少两个声乐声部，或选择 SATB 或 Barbershop 模板，然后输入并应用其音符与来源歌词。" },
            { "Add measures before entering music beyond the end of this score.", "在输入超出此乐谱末尾的音乐前添加小节。" },
            { "Add measures before entering notes beyond the score.", "在输入超出乐谱的音符前添加小节。" },
            { "Add needs an event.", "添加需要一个事件。" },
            { "After quick, enter a note or rest with a length, such as C4q or re.", "quick 之后，输入带长度的音符或休止，如 C4q 或 re。" },
            { "An alternate ending has an unsupported type.", "替代结尾有不受支持的类型。" },
            { "An alternate ending has no number.", "替代结尾没有编号。" },
            { "An alternate ending starts outside the score.", "替代结尾在乐谱之外开始。" },
            { "An arpeggio needs a piano chord and an upward or downward direction.", "琶音需要钢琴和弦与向上或向下方向。" },
            { "An editable copy needs 1 to 16 parts.", "可编辑副本需要 1 到 16 个声部。" },
            { "An editable copy needs 1 to 500 measures.", "可编辑副本需要 1 到 500 个小节。" },
            { "An editable copy needs a partwise MusicXML score.", "可编辑副本需要按声部组织的 MusicXML 乐谱。" },
            { "An event can have only one syllable per lyric verse.", "事件每个歌词段只能有一个音节。" },
            { "An event is outside the score's measures.", "事件在乐谱小节之外。" },
            { "An event refers to a missing part.", "事件引用了缺失的声部。" },
            { "An expression endpoint is outside its measure.", "表现记号端点在其小节之外。" },
            { "An expression is outside the score.", "表现记号在乐谱之外。" },
            { "An expression needs notes or rests at both positions in its voice.", "表现记号需要在其节奏线的两个位置都有音符或休止。" },
            { "An expression range is required.", "需要表现记号范围。" },
            { "An unpitched percussion sound cannot be placed on a pitched part.", "无音高打击乐声音不能放在有音高声部上。" },
            { "An unsupported written pitch or microtonal accidental was found.", "发现不受支持的书面音高或微分音临时记号。" },
            { "Apply the practice notes before opening the Reader preview.", "打开读谱器预览前应用练习注释。" },
            { "Beat subdivisions must have a supported exact timing. A rounded triplet may use at least eight decimal places.", "拍细分必须有受支持的确切时值。四舍五入的三连音可使用至少八位小数。" },
            { "Begin the bracket slur on a note or chord.", "在音符或和弦上开始括号连音线。" },
            { "Bowed-string fingering is open 0 through 4; supplied strings are numbered 1 through 4.", "弓弦指法为空弦 0 到 4；提供的弦编号 1 到 4。" },
            { "Bowing marks need a violin, viola or cello note.", "弓法标记需要小提琴、中提琴或大提琴音符。" },
            { "Braille music needs a partwise MusicXML score.", "盲文音乐需要按声部组织的 MusicXML 乐谱。" },
            { "Capo must be 0–12.", "变调夹必须是 0–12。" },
            { "ChatGPT returned neither an explanation, question nor proposed edits. Your reply is kept.", "ChatGPT 既未返回解释、问题也未返回建议编辑。你的回复被保留。" },
            { "Check ", "检查 " },
            { "Choose Nashville major tonic in Score settings before entering a number chord.", "输入数字和弦前在乐谱设置中选择 Nashville 大调主音。" },
            { "Choose Pitch letter and Pitch octave, or type a piano note such as C4 quarter.", "选择音高字母与音高八度，或输入如 C4 quarter 的钢琴音符。" },
            { "Choose a Guitar or Piano part for a playable Nashville chord, or put a number in an event's Chord symbol field.", "为可演奏的 Nashville 和弦选择吉他或钢琴声部，或在事件的和弦标记字段中放入数字。" },
            { "Choose a Piano or Harp part at beat 1 and enter a right-hand line followed by a left-hand line.", "在第 1 拍选择钢琴或竖琴声部并输入右手线后跟左手线。" },
            { "Choose a different target within two octaves.", "在两个八度内选择不同目标。" },
            { "Choose a guitar or ukulele part for a strum or picking pattern.", "为扫弦或拨弦模式选择吉他或尤克里里声部。" },
            { "Choose a measure from 1 through 500.", "选择 1 到 500 的小节。" },
            { "Choose a measure in the open score.", "选择打开乐谱中的小节。" },
            { "Choose a named percussion sound, such as Acoustic Snare or Bass Drum 1.", "选择命名的打击乐声音，如 Acoustic Snare 或 Bass Drum 1。" },
            { "Choose a pitched note with a supplied string and fret.", "选择带提供弦与品的有音高音符。" },
            { "Choose a pitched staff part. Braille pitches do not supply tablature fingering.", "选择有音高的谱表声部。盲文音高不提供六线谱指法。" },
            { "Choose a playback passage of ten minutes or less.", "选择十分钟或更短的播放乐段。" },
            { "Choose a quieter starting and louder ending dynamic for crescendo, or the reverse for diminuendo.", "为渐强选择更弱的起始与更强的结束力度，或为渐弱反之。" },
            { "Choose a score template.", "选择乐谱模板。" },
            { "Choose a score with one instrument part.", "选择带一个乐器声部的乐谱。" },
            { "Choose a slash bass below the chord root.", "选择和弦根音下方的斜线低音。" },
            { "Choose a supplied General MIDI percussion sound.", "选择提供的 General MIDI 打击乐声音。" },
            { "Choose a supported Nashville major tonic in Score settings.", "在乐谱设置中选择受支持的 Nashville 大调主音。" },
            { "Choose a supported Save as type.", "选择受支持的另存为类型。" },
            { "Choose a supported type: Piano, Guitar, Bass, Ukulele, Voice, Violin, Viola, Cello, Harp, Percussion, Timpani or Harmonica.", "选择受支持的类型：钢琴、吉他、贝斯、尤克里里、声乐、小提琴、中提琴、大提琴、竖琴、打击乐、定音鼓或口琴。" },
            { "Choose a valid copy destination.", "选择有效的复制目标。" },
            { "Choose a valid starting measure and beat in Enter music.", "在“输入音乐”中选择有效的起始小节与拍。" },
            { "Choose an ending tempo in the requested direction.", "在请求方向上选择结束速度。" },
            { "Choose an existing measure, or add measures first.", "选择现有小节，或先添加小节。" },
            { "Choose an existing note and supply the lyric.", "选择现有音符并提供歌词。" },
            { "Choose an existing ordered measure range.", "选择现有的有序小节范围。" },
            { "Choose an existing playback range.", "选择现有的播放范围。" },
            { "Choose an existing staff and voice for the expression.", "为表现记号选择现有谱表与节奏线。" },
            { "Choose an existing string and fret 0 to 36.", "选择现有弦与 0 到 36 的品。" },
            { "Choose an insertion point and a positive measure count, keeping at most 500 measures.", "选择插入点与正的小节数，保持最多 500 个小节。" },
            { "Choose another vocal part as the destination.", "选择另一声乐声部作为目标。" },
            { "Choose between 1 and 500 measures.", "选择 1 到 500 个小节。" },
            { "Choose lyric verse 1 through 20.", "选择歌词段 1 到 20。" },
            { "Choose new harmonic string, base fret and touching fret explicitly before transposing this passage.", "移调此乐段前明确选择新的泛音弦、基础品与触弦品。" },
            { "Choose one articulation per event; use a quoted direction for additional written detail.", "每个事件选择一个演奏法；用引用的指示表示额外书面细节。" },
            { "Choose one pitched note for an expressive instruction.", "为表现指示选择一个有音高音符。" },
            { "Choose or type the beat where this note begins.", "选择或输入此音符开始的拍。" },
            { "Choose staff 1–2 for piano or harp, staff 1 for other parts, and rhythm line 1–8.", "钢琴或竖琴选择谱表 1–2，其他声部选择谱表 1，节奏线 1–8。" },
            { "Choose the vocal part whose lyrics should be copied.", "选择应复制其歌词的声乐声部。" },
            { "Choose whole, half, quarter, eighth, 16th, 32nd, 64th or 128th, with up to three rhythm dots.", "选择全音符、二分、四分、八分、十六分、三十二分、六十四分或一百二十八分音符，最多三个附点。" },
            { "Clear the pickup in Score settings before changing the first measure.", "更改第一小节前在乐谱设置中清除弱起。" },
            { "Close a bracket slur after a later note in the same voice.", "在同一节奏线的较后音符后关闭括号连音线。" },
            { "Close the current bracket slur before opening another.", "打开另一括号连音线前关闭当前括号连音线。" },
            { "Close the matching hairpin after its last note or chord in the same voice.", "在同一节奏线其最后一个音符或和弦后关闭匹配的渐强渐弱记号。" },
            { "Close the quotation mark around a lyric or direction.", "关闭歌词或指示周围的引号。" },
            { "Complete each hairpin with its matching closing sign.", "用其匹配的关闭符号完成每个渐强渐弱记号。" },
            { "Complete the bracket slur with its closing sign.", "用其关闭符号完成括号连音线。" },
            { "Complete the pedal range with pedal up after a later note or rest.", "在较后音符或休止后用抬踏板完成踏板范围。" },
            { "Complete the sign with a note or rest.", "用音符或休止完成符号。" },
            { "Computer Braille entry received an unsupported character. Check your input mode or type numbered dots.", "电脑盲文输入收到不受支持的字符。检查你的输入模式或输入编号点。" },
            { "Copy the whole expression range, or remove that expression before copying.", "复制整个表现记号范围，或在复制前移除该表现记号。" },
            { "Describe the change first.", "先描述更改。" },
            { "Describe the music to add or change.", "描述要添加或更改的音乐。" },
            { "Each expression needs a unique ID.", "每个表现记号需要唯一 ID。" },
            { "Each part needs a name of up to 80 characters.", "每个声部需要最多 80 个字符的名称。" },
            { "Each part needs its own ID.", "每个声部需要其自己的 ID。" },
            { "Empty score action.", "乐谱操作为空。" },
            { "End tempo must be 20 to 300 BPM.", "结束速度必须是 20 到 300 BPM。" },
            { "Enter Braille music first.", "先输入盲文音乐。" },
            { "Enter an octave sign before the first note. Dot 5 sets octave 4.", "在第一个音符前输入八度符号。点 5 设置八度 4。" },
            { "Enter and apply music, select its note or rest on Score, then choose String or harp markings.", "输入并应用音乐，在乐谱上选择其音符或休止，然后选择“弦或竖琴标记”。" },
            { "Enter at least one note, chord or rest first.", "先输入至少一个音符、和弦或休止。" },
            { "Enter between 1 and 2,000 characters of Braille music.", "输入 1 到 2,000 个字符的盲文音乐。" },
            { "Enter each lyric syllable with its intended note or chord.", "将每个歌词音节与其预定音符或和弦一起输入。" },
            { "Enter pedal markings in the principal piano voice at a note or rest.", "在主要钢琴节奏线的音符或休止处输入踏板标记。" },
            { "Event pitch and lyric lists are required.", "需要事件音高与歌词列表。" },
            { "Finish or stop the current operation before dictating.", "听写前完成或停止当前操作。" },
            { "Finish the previous pedal range first.", "先完成前一踏板范围。" },
            { "First and second endings cannot yet be copied into Composer.", "第一与第二结尾尚不能复制到作曲器。" },
            { "For Piano, give an octave: Nashville 1 chord octave 4 quarter.", "钢琴请给出八度：Nashville 1 chord octave 4 quarter。" },
            { "For a fretted note, choose Change fret and pitch.", "品格音符请选择“更改品与音高”。" },
            { "Fretted-instrument TAB needs an explicit string/fret for every pitch. Choose staff notation or supply the fingering.", "品格乐器六线谱需要每个音高的明确弦/品。选择五线谱或提供指法。" },
            { "Give a piano chord's root octave, for example C4 major chord, or list its pitches with plus.", "给出钢琴和弦的根音八度，例如 C4 major chord，或用 plus 列出其音高。" },
            { "Give each chord one strum direction; use then for another attack.", "每个和弦给一个扫弦方向；另一击弦用 then。" },
            { "Give each part a distinct name so entry and playback can identify it.", "给每个声部一个不同的名称，以便输入与播放能识别它。" },
            { "Give one dynamic for this event; use another event or an expression range for a change.", "为此事件给一个力度；更改用另一事件或表现记号范围。" },
            { "Give the note after the dynamic or hairpin an octave sign.", "给力度或渐强渐弱记号后的音符一个八度符号。" },
            { "Give the score a title of 1 to 200 characters.", "给乐谱一个 1 到 200 个字符的标题。" },
            { "Guitar named shapes use strings and frets; omit octave from this number chord.", "吉他命名指法使用弦与品；从此数字和弦省略八度。" },
            { "Guitar uses six open strings; bass and ukulele use four. Supply every sounding pitch in string 1 first order.", "吉他使用六根空弦；贝斯与尤克里里使用四根。按 1 弦在前的顺序提供每个发声音高。" },
            { "Hammer-on goes to a higher fret, pull-off to a lower fret, and slide to a different fret.", "击弦到更高品，勾弦到更低品，滑音到不同品。" },
            { "Harp pedal settings belong to a harp part.", "竖琴踏板设置属于竖琴声部。" },
            { "Harp pedals need all seven settings in D C B E F G A order.", "竖琴踏板需要按 D C B E F G A 顺序的全部七个设置。" },
            { "Harp pedals use dots 12 for flat, dot 2 for natural and dots 23 for sharp.", "竖琴踏板用点 12 表示降号，点 2 表示还原号，点 23 表示升号。" },
            { "Keep one description within 100,000 characters.", "将一个描述保持在 100,000 个字符内。" },
            { "Key signatures range from seven flats to seven sharps.", "调号范围从七个降号到七个升号。" },
            { "Load and choose an available ChatGPT model first. Direct entry needs no connection.", "先加载并选择可用的 ChatGPT 模型。直接输入不需要连接。" },
            { "Local Windows English speech recognition is not installed. You can type, or use Windows+H in the entry box if Windows dictation is available.", "未安装本地 Windows 英文语音识别。你可以打字，或在 Windows 听写可用时在输入框中使用 Windows+H。" },
            { "Lyrics need a note, a verse number 1–20 and up to 500 characters.", "歌词需要音符、段号 1–20 与最多 500 个字符。" },
            { "Measure settings are missing.", "小节设置缺失。" },
            { "Measure settings must refer to unique existing measures.", "小节设置必须引用唯一的现有小节。" },
            { "Measure text is too long.", "小节文本太长。" },
            { "No applied change to undo.", "没有已应用的更改可撤销。" },
            { "No change to redo.", "没有更改可重做。" },
            { "No lyrics can be copied to the chosen voices at matching measure, beat and duration on normal rhythm line 1. Existing words are protected unless Replace existing words is checked. Different rhythms need individual lyric entry.", "在普通节奏线 1 上匹配的小节、拍与时值处，无法将歌词复制到所选节奏线。除非勾选“替换现有词”，否则现有词受保护。不同节奏需要单独输入歌词。" },
            { "No proposed changes were returned.", "未返回建议的更改。" },
            { "Only dot 5, the supplied-rest sign, may precede a rest.", "只有点 5（提供的休止符号）可在休止之前。" },
            { "Open an available MusicXML file up to 25 MB.", "打开最多 25 MB 的可用 MusicXML 文件。" },
            { "Open an original MusicXML score with Ctrl+O before choosing Edit as composition.", "选择“编辑为作曲”前用 Ctrl+O 打开原始 MusicXML 乐谱。" },
            { "Open an uncompressed MusicXML score with Ctrl+O. Then choose Correct music in a copy.", "用 Ctrl+O 打开未压缩的 MusicXML 乐谱。然后选择“在副本中纠正音乐”。" },
            { "Open the MusicXML score and move to the measure you want to correct.", "打开 MusicXML 乐谱并移动到你要纠正的小节。" },
            { "Part details are missing.", "声部细节缺失。" },
            { "Part volume must be between 0 and 100 percent.", "声部音量必须在 0 到 100 百分比之间。" },
            { "Parts with different key signatures cannot be copied together.", "不同调号的声部不能一起复制。" },
            { "Pedal up must follow a later note or rest in the same hand as pedal down.", "抬踏板必须跟随与踩踏板同一只手的较后音符或休止。" },
            { "Piano fingers are numbered 1 through 5.", "钢琴手指编号 1 到 5。" },
            { "Pitch is outside the supported MIDI range.", "音高在受支持的 MIDI 范围之外。" },
            { "Place a fermata after a complete note, chord or rest.", "在完整音符、和弦或休止后放置延长记号。" },
            { "Place a short slur after a note or chord.", "在音符或和弦后放置短连音线。" },
            { "Preview a valid proposal first.", "先预览有效提议。" },
            { "Preview and apply this group before entering more than 1,000 notes.", "输入超过 1,000 个音符前预览并应用此组。" },
            { "Project file is missing or larger than 64 MB.", "项目文件缺失或大于 64 MB。" },
            { "Put a bracket slur outside the note's accidental and octave sign.", "将括号连音线放在音符的临时记号与八度符号之外。" },
            { "Put a chord interval directly after its note.", "将和弦音程直接放在其音符之后。" },
            { "Put a fingering sign immediately after its note or chord interval.", "将指法符号紧接在其音符或和弦音程之后。" },
            { "Put a hairpin opening before the note in a piano voice. Close any earlier hairpin first.", "在钢琴节奏线的音符前放置渐强渐弱记号开头。先关闭任何较早的渐强渐弱记号。" },
            { "Put a tie immediately after its note or interval.", "将连音紧接在其音符或音程之后。" },
            { "Put dynamics, hairpins and articulations before a note or chord.", "将力度、渐强渐弱记号与演奏法放在音符或和弦之前。" },
            { "Put one articulation before the note's accidental and octave sign.", "在音符的临时记号与八度符号前放一个演奏法。" },
            { "Put one harp pedal diagram before its note or rest.", "在其音符或休止前放一个竖琴踏板图。" },
            { "Put one sharp, flat or natural before the octave sign and note.", "在八度符号与音符前放一个升号、降号或还原号。" },
            { "Put the arpeggio sign before the first note of a piano chord.", "将琶音符号放在钢琴和弦的第一个音符之前。" },
            { "Put the bow sign before its note or chord.", "将弓法符号放在其音符或和弦之前。" },
            { "Put the division or part-measure in-accord between complete passages.", "将划分或部分小节 in-accord 放在完整乐段之间。" },
            { "Put the dynamic before the accidental and octave sign of its note.", "将力度放在其音符的临时记号与八度符号之前。" },
            { "Remove or adjust expressions crossing the deleted measures first.", "先移除或调整跨越已删除小节的表现记号。" },
            { "Reopen the score and select its musical part first.", "先重新打开乐谱并选择其音乐声部。" },
            { "Repeat play counts disagree between parts.", "声部之间的反复演奏遍数不一致。" },
            { "Repeated sounding pitches need different explicitly supplied guitar, bass or ukulele strings.", "重复的发声音高需要不同的明确提供的吉他、贝斯或尤克里里弦。" },
            { "Replace needs an event.", "替换需要一个事件。" },
            { "Review and apply these notes before entering another group.", "输入另一组前检查并应用这些音符。" },
            { "Score settings are missing.", "乐谱设置缺失。" },
            { "Select a violin, viola or cello note for bowing or fingering.", "为弓法或指法选择小提琴、中提琴或大提琴音符。" },
            { "Select a violin, viola, cello or harp event. Add the intended part first if needed.", "选择小提琴、中提琴、大提琴或竖琴事件。如需要，先添加预定声部。" },
            { "Select an applied note to edit. Left or Right Arrow moves between written positions.", "选择要编辑的已应用音符。左或右箭头在书面位置之间移动。" },
            { "Select an event first.", "先选择一个事件。" },
            { "Select an event to edit.", "选择要编辑的事件。" },
            { "Select guitar string 1–6, or bass or ukulele string 1–4 in the selected part.", "在所选声部中选择吉他 1–6 弦，或贝斯或尤克里里 1–4 弦。" },
            { "Slide up needs a higher fret; slide down needs a lower fret.", "上滑需要更高品；下滑需要更低品。" },
            { "Source directions or chord symbols are too long.", "来源指示或和弦标记太长。" },
            { "Spell this unusual chord explicitly with pitch names.", "用音高名称明确拼写此不寻常和弦。" },
            { "Split a linked interval larger than two octaves into reattacked notes.", "将大于两个八度的连接音程拆为重新击弦的音符。" },
            { "Start the tuplet before its first note or rest. Finish a previous group first.", "在连音组的第一个音符或休止前开始连音组。先完成前一组。" },
            { "String numbers cannot be negative.", "弦号不能为负。" },
            { "Strum patterns use D for down, U for up, and - for a rest.", "扫弦模式用 D 表示下扫，U 表示上扫，- 表示休止。" },
            { "Supply a pattern and an existing measure range.", "提供模式与现有小节范围。" },
            { "Supply a pitch with octave, a rest, or an explicit guitar string and fret.", "提供带八度的音高、休止，或明确的吉他弦与品。" },
            { "Supply each harmonic string and base fret.", "提供每个泛音弦与基础品。" },
            { "Supply each played string and fret once, without ties.", "每个演奏的弦与品提供一次，不带连音。" },
            { "Supply pitches with octaves, string-fret pairs, a rest, or repeat chord.", "提供带八度的音高、弦-品对、休止，或 repeat chord。" },
            { "Supply the preceding single string and fret before a hammer-on, pull-off or slide target.", "在击弦、勾弦或滑音目标前提供前面的单个弦与品。" },
            { "Supply the previous note for a directed slide.", "为定向滑音提供前一音符。" },
            { "Supply the starting string and fret and a target fret from 0 to 36.", "提供起始弦与品以及 0 到 36 的目标品。" },
            { "Sustain pedal applies to piano parts.", "延音踏板适用于钢琴声部。" },
            { "Tablature, percussion, or octave clefs need a supported standard staff for an editable copy.", "六线谱、打击乐或八度谱号需要受支持的标准谱表以制作可编辑副本。" },
            { "Tempo must be 20–300 quarter notes per minute.", "速度必须是每分钟 20–300 个四分音符。" },
            { "That fret would put this note outside the supported pitch range.", "该品会使此音符超出受支持的音高范围。" },
            { "The ChatGPT question is too long. Your score is unchanged.", "ChatGPT 问题太长。你的乐谱不变。" },
            { "The MusicXML file exceeds the import limit.", "MusicXML 文件超出导入限制。" },
            { "The composer conversation is full. Your answer is kept. Start a new composition request to continue.", "作曲器对话已满。你的答案被保留。开始新的作曲请求以继续。" },
            { "The destination must be playable on the selected string.", "目标必须能在所选弦上演奏。" },
            { "The entry beat is outside this measure.", "输入拍在此小节之外。" },
            { "The event to delete no longer exists.", "要删除的事件不再存在。" },
            { "The event to replace no longer exists.", "要替换的事件不再存在。" },
            { "The expression must end after it starts.", "表现记号必须在其开始后结束。" },
            { "The expression no longer exists.", "表现记号不再存在。" },
            { "The interpretation both asked a question and supplied edits. Resolve the question first.", "解释既问了问题又提供了编辑。先解决问题。" },
            { "The interpretation did not contain a complete proposed edit.", "解释不包含完整的建议编辑。" },
            { "The interpretation omitted the edit list.", "解释省略了编辑列表。" },
            { "The linked note needs an immediately preceding note on the same supplied string and rhythm line.", "连音需要在同一提供的弦与节奏线上有紧接的前一音符。" },
            { "The part to remove no longer exists.", "要移除的声部不再存在。" },
            { "The parts have conflicting time signatures or tempos.", "声部有冲突的拍号或速度。" },
            { "The pattern uses a string without a supplied fret.", "模式使用了没有提供品的弦。" },
            { "The pitch disagrees with the supplied string and fret.", "音高与提供的弦与品不一致。" },
            { "The requested length exceeds this score.", "请求的长度超出此乐谱。" },
            { "The saved Braille music entry is too long.", "已保存的盲文音乐条目太长。" },
            { "The saved beat field is too long.", "已保存的拍字段太长。" },
            { "The saved clarification is too long.", "已保存的澄清太长。" },
            { "The saved composer conversation is too long.", "已保存的作曲器对话太长。" },
            { "The saved description is too long.", "已保存的描述太长。" },
            { "The saved note-entry draft is invalid.", "已保存的音符输入草稿无效。" },
            { "The saved note-entry draft is too large.", "已保存的音符输入草稿太大。" },
            { "The saved piano chord is invalid.", "已保存的钢琴和弦无效。" },
            { "The saved piano note positions are invalid.", "已保存的钢琴音符位置无效。" },
            { "The score contains a pitch beyond the supported Braille octaves.", "乐谱包含超出受支持盲文八度的音高。" },
            { "The score exceeds the editable event limit.", "乐谱超出可编辑事件限制。" },
            { "The score gives invalid MusicXML divisions.", "乐谱给出无效的 MusicXML divisions。" },
            { "The score uses a beat subdivision that cannot be represented exactly.", "乐谱使用无法确切表示的拍细分。" },
            { "The score, description or reply changed while interpreting. The response was discarded; send the current request again.", "解释期间乐谱、描述或回复已更改。响应被丢弃；再次发送当前请求。" },
            { "The selected playback part is no longer in the score.", "所选播放声部不再在乐谱中。" },
            { "The source has more than one lyric note at the same position. Edit those lyrics separately.", "来源在同一位置有多个歌词音符。分开编辑那些歌词。" },
            { "The stated sounding pitch disagrees with the harmonic string, base fret and touching fret.", "所述发声音高与泛音弦、基础品与触弦品不一致。" },
            { "The tuplet ratio cannot be represented.", "连音组比率无法表示。" },
            { "The written pitch must fit MusicXML octaves 0–9.", "书面音高必须适合 MusicXML 八度 0–9。" },
            { "This MusicXML has changed outside the composer. Its embedded project may be outdated. Open the MusicXML in the reader or open the original .speaktabscore project; outside edits will not be silently discarded.", "此 MusicXML 已在作曲器外更改。其嵌入项目可能已过时。在读谱器中打开 MusicXML 或打开原始 .speaktabscore 项目；外部编辑不会被默默丢弃。" },
            { "This MusicXML was not saved by the score composer. Open it in the existing reader; arbitrary imported-score editing is not yet supported here.", "此 MusicXML 不是由乐谱作曲器保存的。在现有读谱器中打开它；此处尚不支持任意导入乐谱编辑。" },
            { "This choice leaves the note as it is.", "此选择使音符保持原样。" },
            { "This correction needs a partwise MusicXML score.", "此纠正需要按声部组织的 MusicXML 乐谱。" },
            { "This duration cannot be represented precisely. Choose a supported note length and tuplet ratio.", "此时值无法精确表示。选择受支持的音符长度与连音组比率。" },
            { "This in-accord exceeds the eight rhythm lines available on this staff.", "此 in-accord 超出此谱表可用的八条节奏线。" },
            { "This interval repeats a pitch already in the chord.", "此音程重复了已在和弦中的音高。" },
            { "This is not a supported SpeakTab score project.", "这不是受支持的 SpeakTab 乐谱项目。" },
            { "This measure has no timed note or rest to correct.", "此小节没有带时值的音符或休止可纠正。" },
            { "This note is no longer in the score. Read the refreshed list and choose it again.", "此音符不再在乐谱中。阅读刷新后的列表并再次选择它。" },
            { "This pitch already has a tie.", "此音高已有连音。" },
            { "This project uses an unsupported file format.", "此项目使用不受支持的文件格式。" },
            { "This score exceeds 20,000 authored events.", "此乐谱超出 20,000 个创作事件。" },
            { "This score is too large for a single interpretation request. Use the direct controls or a smaller score.", "此乐谱对单个解释请求太大。使用直接控件或更小的乐谱。" },
            { "This score measure is unavailable for Braille music.", "此乐谱小节对盲文音乐不可用。" },
            { "This score needs an instrument-specific layout outside the current transcription.", "此乐谱需要当前转录之外的乐器特定布局。" },
            { "This score part is unavailable for Braille music.", "此乐谱声部对盲文音乐不可用。" },
            { "This selection contains only rests.", "此选择只包含休止。" },
            { "Time or key changes inside a measure cannot be copied.", "小节内的拍号或调号更改不能复制。" },
            { "Transpose by at most four octaves at once.", "一次最多移调四个八度。" },
            { "Transposition leaves the supplied guitar string's fret range. Choose new fingerings first.", "移调超出提供的吉他弦品格范围。先选择新指法。" },
            { "Transposition would leave the supported pitch range.", "移调会超出受支持的音高范围。" },
            { "Tuplet counts must be between 1 and 9 actual notes and 1 and 8 normal notes.", "连音组计数必须在 1 到 9 个实际音符与 1 到 8 个正常音符之间。" },
            { "Unpitched percussion needs a named General MIDI sound, without a pitched note or fingering.", "无音高打击乐需要命名的 General MIDI 声音，不带音高音符或指法。" },
            { "Use a group of three, five, seven or nine notes.", "使用三个、五个、七个或九个音符的组。" },
            { "Use a measure break only after filling a measure and before another event.", "仅在填满小节后且在另一事件前使用小节断开。" },
            { "Use a pitch with an octave, such as C4, F#4 or Bb3. C4 is middle C.", "使用带八度的音高，如 C4、F#4 或 Bb3。C4 是中央 C。" },
            { "Use a positive beat length expressible through 128th notes.", "使用可通过一百二十八分音符表示的正拍长度。" },
            { "Use a separate line for each different measure, beat, staff or voice.", "每个不同的小节、拍、谱表或节奏线使用单独一行。" },
            { "Use a supported dynamic.", "使用受支持的力度。" },
            { "Use at most three rhythm dots after a note or rest.", "音符或休止后最多使用三个附点。" },
            { "Use existing measures and tempos from 20 to 300 BPM.", "使用现有小节与 20 到 300 BPM 的速度。" },
            { "Use fingerings on bowed or fretted standard-staff parts and string marks on bowed parts.", "在弓弦或品格标准谱表声部上使用指法，在弓弦声部上使用弦标记。" },
            { "Use no more than a double accidental.", "最多使用双重临时记号。" },
            { "Use one explicit string/fret per direct phrase; use note controls or ChatGPT for a guitar chord.", "每个直接短语使用一个明确的弦/品；吉他和弦使用音符控件或 ChatGPT。" },
            { "Use one note per supplied instrument string: guitar 1–6, or bass or ukulele 1–4, and frets 0–36.", "每根提供的乐器弦使用一个音符：吉他 1–6，或贝斯或尤克里里 1–4，品 0–36。" },
            { "Use one octave sign before the note.", "在音符前使用一个八度符号。" },
            { "Use pitches within the sub octave through the super octave.", "使用次八度到超八度内的音高。" },
            { "Use plus for simultaneous percussion hits, or separate phrases for successive hits.", "同时打击乐打击用 plus，连续打击用分开的短语。" },
            { "Use repeat chord after a chord in the same part, without adding new notes to that phrase.", "在同一声部的和弦后使用 repeat chord，不向该短语添加新音符。" },
            { "Use six-dot Unicode Braille or numbered dots in one entry.", "在一个条目中使用六点 Unicode 盲文或编号点。" },
            { "Use supplied string-fret pairs or pitch names, not both, in this phrase.", "在此短语中使用提供的弦-品对或音高名称，不要两者都用。" },
            { "Use the left-hand sign on the second line and enter the same number of measures in both hands.", "在第二行使用左手符号并在双手中输入相同数量的小节。" },
            { "With a capo, say chord shape explicitly, or supply exact string-fret pairs; a shape name does not guarantee the sounding key.", "有变调夹时，明确说出和弦指法，或提供确切的弦-品对；指法名称不保证发声调。" },
            { "Written repeats support 2–8 total plays.", "书面反复支持 2–8 遍总演奏。" },
            { "Applied score reading", "已应用乐谱阅读" },
            { "Music already added. Left and Right Arrow move between written positions. Up and Down Arrow move between simultaneous notes or staves. Ctrl+Page Down and Ctrl+Page Up move by measure. Ctrl+P plays the applied score.", "已加入的音乐。左与右箭头在书面位置之间移动。上与下箭头在同时音符或谱表之间移动。Ctrl+Page Down 与 Ctrl+Page Up 按小节移动。Ctrl+P 播放已应用乐谱。" },
            { "Applied score reading. No notes added yet.", "已应用乐谱阅读。尚未加入音符。" },
            { "No notes have been added to the score yet.", "尚未向乐谱加入音符。" },
            { "No later written note on this staff.", "此谱表上没有更靠后的书面音符。" },
            { "No earlier written note on this staff.", "此谱表上没有更靠前的书面音符。" },
            { "This measure has no applied note at the current position.", "此小节在当前位置没有已应用音符。" },
            { "No other note or staff at measure {0}, beat {1}.", "第{0}小节第{1}拍没有其他音符或谱表。" },
            { "Already at the first measure.", "已在第一小节。" },
            { "Already at the last measure.", "已在最后一小节。" },
            { "Measure {0} has no applied notes. Left or Right Arrow finds the nearest written position; Ctrl+Page Up or Ctrl+Page Down moves by measure.", "第{0}小节没有已应用音符。左或右箭头找最近的书面位置；Ctrl+Page Up 或 Ctrl+Page Down 按小节移动。" },
            { "Add the notes, chords and rests entered in this window.", "添加在此窗口输入的音符、和弦与休止。" },
            { "Delete the selected event. The unfilled time becomes a rest.", "删除所选事件。未填的时间变为休止。" },
            { "Remove this part and all of its musical events.", "移除此声部及其所有音乐事件。" },
            { "Select an event to delete.", "选择要删除的事件。" },
            { "Direct entry: a named measure continues through following instructions until another measure is named. Other omitted values use the displayed part, staff, voice, beat and duration.", "直接输入：命名的小节在后续指示中持续，直到命名另一小节。其他省略的值使用显示的声部、谱表、节奏线、拍与时值。" },
            { "natural", "自然" },
            { "artificial", "人工" },
            { "Choose a harmonic touch 12, 7, 19, 5 or 24 frets above the base fret. Other nodes need explicit sounding-pitch support before they can be entered.", "选择基础品上方 12、7、19、5 或 24 品的泛音触弦。其他节点在输入前需要明确的实际发声音高支持。" },
            { "Choose an existing fretted-instrument string.", "选择现有的品格乐器弦。" },
            { "Choose ordinary, natural harmonic or artificial harmonic.", "选择普通、自然泛音或人工泛音。" },
            { "A touching fret needs a harmonic type.", "触弦品需要泛音类型。" },
            { "Supply the base fret and a higher touching fret relative to the capo.", "提供基础品与相对于变调夹的更高触弦品。" },
            { "A natural harmonic uses base fret 0; an artificial harmonic needs a fretted base note above 0.", "自然泛音使用基础品 0；人工泛音需要 0 以上的按弦基础音。" },
            { "Added to score. ", "已加入乐谱。" },
            { " Not yet in the score. ", " 尚未进入乐谱。" },
            { "Waiting for review; not yet in the score. ", "等待检查；尚未进入乐谱。" },
            { "Last entered note or group removed. ", "最后输入的音符或组已移除。" },
            { "Project and unfinished entry saved. ", "项目与未完成输入已保存。" },
            { "Save cancelled; unfinished entry remains open. ", "保存已取消；未完成输入保持打开。" },
            { "There are no entered notes to remove.", "没有已输入的音符可移除。" },
            { "Add this percussion sound to simultaneous hits", "将此打击乐声音加入同时打击" },
            { "Choose notes by", "选择音符方式" },
            { "Composer commands", "作曲器命令" },
            { "Expression over a passage", "乐段上的表现记号" },
            { "Expression to edit", "要编辑的表现记号" },
            { "Fretted instrument capo", "品格乐器变调夹" },
            { "Guitar playback sound", "吉他播放音色" },
            { "How to enter notes", "如何输入音符" },
            { "Instrument", "乐器" },
            { "Key signature", "调号" },
            { "Mute this part during playback", "播放时静音此声部" },
            { "Nashville major tonic for number chords", "数字和弦的 Nashville 大调主音" },
            { "Notes entered in this window", "在此窗口输入的音符" },
            { "Number of measures", "小节数" },
            { "Open command", "打开命令" },
            { "Open strings — string 1 first", "空弦——1弦在前" },
            { "Part name", "声部名称" },
            { "Pickup length in quarter notes, 0 for none", "弱起长度（四分音符数），无则 0" },
            { "Playback volume percent", "播放音量百分比" },
            { "Quarter notes per minute", "每分钟四分音符数" },
            { "Remove selected expression", "移除所选表现记号" },
            { "Search commands", "搜索命令" },
            { "Solo this part during playback", "播放时独奏此声部" },
            { "Time signature and key signature", "拍号与调号" },
            { "Time signature: beat unit", "拍号：拍单位" },
            { "Time signature: beats per measure", "拍号：每小节拍数" },
            { "Ukulele tuning preset", "尤克里里调弦预设" },
            { "Upper or single staff clef", "高音或单谱表谱号" },
            { "Word or syllable type", "词或音节类型" },
            { "Write fretted instrument as tablature", "品格乐器写为六线谱" },
            { "Upper piano staff (staff 1)", "钢琴高音谱表（第1谱表）" },
            { "Lower piano staff (staff 2)", "钢琴低音谱表（第2谱表）" },
            { "Upper harp staff (staff 1)", "竖琴高音谱表（第1谱表）" },
            { "Lower harp staff (staff 2)", "竖琴低音谱表（第2谱表）" },
            { "Single staff (staff 1)", "单谱表（第1谱表）" },
            { "2 — another rhythm on this staff", "2 — 此谱表上的另一节奏" },
            { "3 — another rhythm on this staff", "3 — 此谱表上的另一节奏" },
            { "4 — another rhythm on this staff", "4 — 此谱表上的另一节奏" },
            { "5 — another rhythm on this staff", "5 — 此谱表上的另一节奏" },
            { "6 — another rhythm on this staff", "6 — 此谱表上的另一节奏" },
            { "7 — another rhythm on this staff", "7 — 此谱表上的另一节奏" },
            { "8 — another rhythm on this staff", "8 — 此谱表上的另一节奏" },
            { "Vibrato", "颤音" },
            { "slight vibrato", "轻颤音" },
            { "wide vibrato", "宽颤音" },
            { "Articulation", "演奏法" },
            { "staccato", "断音" },
            { "tenuto", "保持音" },
            { "accent", "重音" },
            { "strong-accent", "强重音" },
            { "staccatissimo", "极断音" },
            { "hammer-on", "击弦" },
            { "pull-off", "勾弦" },
            { "slide", "滑音" },
            { "Guitar stroke", "吉他扫弦" },
            { "down", "下扫" },
            { "up", "上扫" },
            { "Add one event. All supplied pitches sound together.", "添加一个事件。所有提供的音高一起发声。" },
            { "Replace the selected event; other events stay unchanged.", "替换所选事件；其他事件保持不变。" },
            { "Use a pitch such as C4, or string 1 fret 0, optionally followed by tie. Put each simultaneous pitch on a separate line.", "使用如 C4 的音高，或 string 1 fret 0，可选跟 tie。每个同时音高放单独一行。" },
            { "Select guitar string 1–6, or bass or ukulele string 1–4.", "选择吉他 1–6 弦，或贝斯或尤克里里 1–4 弦。" },
            { "single", "完整词" },
            { "begin", "词首" },
            { "middle", "词中" },
            { "end", "词尾" },
            { "Inserting and deleting measures affects all parts. Choose All parts.", "插入与删除小节影响所有声部。选择“所有声部”。" },
            { ". Review all affected events before applying.", "。应用前检查所有受影响事件。" },
            { "7 flats — C-flat major / A-flat minor", "7 个降号 — 降 C 大调 / 降 A 小调" },
            { "6 flats — G-flat major / E-flat minor", "6 个降号 — 降 G 大调 / 降 E 小调" },
            { "5 flats — D-flat major / B-flat minor", "5 个降号 — 降 D 大调 / 降 B 小调" },
            { "4 flats — A-flat major / F minor", "4 个降号 — 降 A 大调 / F 小调" },
            { "3 flats — E-flat major / C minor", "3 个降号 — 降 E 大调 / C 小调" },
            { "2 flats — B-flat major / G minor", "2 个降号 — 降 B 大调 / G 小调" },
            { "1 flat — F major / D minor", "1 个降号 — F 大调 / D 小调" },
            { "No sharps or flats — C major / A minor", "无升降号 — C 大调 / A 小调" },
            { "1 sharp — G major / E minor", "1 个升号 — G 大调 / E 小调" },
            { "2 sharps — D major / B minor", "2 个升号 — D 大调 / B 小调" },
            { "3 sharps — A major / F-sharp minor", "3 个升号 — A 大调 / 升 F 小调" },
            { "4 sharps — E major / C-sharp minor", "4 个升号 — E 大调 / 升 C 小调" },
            { "5 sharps — B major / G-sharp minor", "5 个升号 — B 大调 / 升 G 小调" },
            { "6 sharps — F-sharp major / D-sharp minor", "6 个升号 — 升 F 大调 / 升 D 小调" },
            { "7 sharps — C-sharp major / A-sharp minor", "7 个升号 — 升 C 大调 / 升 A 小调" },
            { "Change the score's starting time signature and key signature. ", "更改乐谱的起始拍号与调号。" },
            { " Existing notes keep their stated measures and beats; review the proposed score for any timing conflicts.", " 现有音符保留其所述小节与拍；检查建议的乐谱有无时值冲突。" },
            { "Existing measure-specific time or key changes remain in effect; use Measure tools to change those measures.", "现有的小节特定拍号或调号更改保持有效；使用“小节工具”更改那些小节。" },
            { "These time and key choices apply throughout the score.", "这些拍号与调号选择适用于整个乐谱。" },
            { "Change score settings. Existing note positions stay at their stated measures and beats. Nashville tonic is an entry reference, separate from the written key signature.", "更改乐谱设置。现有音符位置保留在其所述小节与拍。Nashville 主音是输入参考，与书面调号分开。" },
            { "Enter the pickup length in quarter notes, or 0 for none.", "输入弱起长度（四分音符数），无则 0。" },
            { "The pickup needs an exact supported beat subdivision.", "弱起需要确切受支持的拍细分。" },
            { "Keep supplied tuning or enter custom pitches", "保留提供的调弦或输入自定义音高" },
            { "High G — A4 E4 C4 G4, string 1 first", "高 G — A4 E4 C4 G4，1弦在前" },
            { "Low G — A4 E4 C4 G3, string 1 first", "低 G — A4 E4 C4 G3，1弦在前" },
            { "Choose an existing expression to remove.", "选择要移除的现有表现记号。" },
            { "Remove the selected expression.", "移除所选表现记号。" },
            { "Change expression over the specified passage.", "更改指定乐段上的表现记号。" },
            { "whole", "全音符" },
            { "half", "二分音符" },
            { "quarter", "四分音符" },
            { "eighth", "八分音符" },
            { "16th", "十六分音符" },
            { "32nd", "三十二分音符" },
            { "64th", "六十四分音符" },
            { "128th", "一百二十八分音符" },
            { "dotted 16th", "附点十六分音符" },
            { "dotted 32nd", "附点三十二分音符" },
            { "dotted 64th", "附点六十四分音符" },
            { "double dotted 16th", "双附点十六分音符" },
            { "double dotted 32nd", "双附点三十二分音符" },
            { "double dotted 64th", "双附点六十四分音符" },
            { "dotted whole", "附点全音符" },
            { "dotted half", "附点二分音符" },
            { "dotted quarter", "附点四分音符" },
            { "dotted eighth", "附点八分音符" },
            { "double dotted whole", "双附点全音符" },
            { "double dotted half", "双附点二分音符" },
            { "double dotted quarter", "双附点四分音符" },
            { "double dotted eighth", "双附点八分音符" },
            { "Keyboard shortcuts", "键盘快捷键" },
            { "This help document could not be read. Extract the complete current package, keeping its text documents with the app, and try again.", "无法读取此帮助文档。解压完整的当前包，使其文本文档与应用在一起，然后重试。" },
            { "Windows did not allow this help document to be read. Check the extracted package folder permissions.", "Windows 不允许读取此帮助文档。检查解压包文件夹权限。" },
            { "Answer provider: offline, ChatGPT, OpenAI API, Claude API, or Gemini API", "答题服务：离线、ChatGPT、OpenAI API、Claude API 或 Gemini API" },
            { "Bottom number of the time signature. Choose 4 for quarter-note beats, as in 4/4; choose 8 for eighth-note beats, as in 6/8.", "拍号的下位数字。四分音符拍选 4，如 4/4；八分音符拍选 8，如 6/8。" },
            { "Braille music lessons", "盲文音乐课程" },
            { "Braille reading course position", "盲文阅读课程位置" },
            { "Choose a MIDI input, select an action, then choose Learn selected action and press its pedal.", "选择 MIDI 输入，选择一个动作，然后选择“学习所选动作”并踩其踏板。" },
            { "Choose a MIDI input, select an action, then press Learn selected action and the pedal. Save to enable or disable pedal control. Ctrl+Alt+F7 opens this setting directly. Keyboard shortcuts stay available.", "选择 MIDI 输入，选择一个动作，然后按“学习所选动作”并踩踏板。保存以启用或禁用踏板控制。Ctrl+Alt+F7 直接打开此设置。键盘快捷键保持可用。" },
            { "Choose a lesson. Read one step or show the whole lesson. Checked practice is optional.", "选择一课。读一步或显示整课。检查练习是可选的。" },
            { "Choose an exercise. Read all steps, or open a task and check your work.", "选择一个练习。读全部步骤，或打开任务并检查你的作业。" },
            { "Choose musical part...", "选择音乐声部…" },
            { "Choose the written sharps or flats. No sharps or flats means C major or A minor.", "选择书面升号或降号。无升降号表示 C 大调或 A 小调。" },
            { "Clear selected action", "清除所选动作" },
            { "Close reading course", "关闭阅读课程" },
            { "Current Braille music lesson", "当前盲文音乐课程" },
            { "Enable MIDI foot pedal control", "启用 MIDI 脚踏板控制" },
            { "Enter the selected exercise here. Enter starts a second hand on a new line only when needed; it does not check your work. Tab to Check exercise and press Space.", "在此输入所选练习。Enter 仅在需要时在新行开始第二只手；它不检查你的作业。Tab 到“检查练习”并按空格。" },
            { "Find a pedal action", "查找踏板动作" },
            { "Focus the Braille music cells or numbered dots field for the selected exercise.", "聚焦所选练习的盲文音乐格或编号点字段。" },
            { "For private speech, set your screen reader's audio output to your earphones. This setting does not change Windows sound devices. Test your pedal and audio before playing.", "为私密语音，把你的读屏音频输出设为耳机。此设置不改变 Windows 声音设备。演奏前测试你的踏板与音频。" },
            { "Import summary and uncertainties", "导入摘要与不确定之处" },
            { "Learn selected action", "学习所选动作" },
            { "Loading Gemini models from Google AI Studio.", "正在从 Google AI Studio 加载 Gemini 模型。" },
            { "MIDI foot pedal control", "MIDI 脚踏板控制" },
            { "MIDI input device", "MIDI 输入设备" },
            { "MIDI pedal status", "MIDI 踏板状态" },
            { "Message to AI repair, F8", "给 AI 修复的消息，F8" },
            { "New score...", "新建乐谱…" },
            { "Next beat across all staves", "所有谱表的下一拍" },
            { "One pitch per line, such as C4, E4 or G4. All lines in this event sound together. Replace a line to change a tone, or add a line for another simultaneous tone. Choose Duration and position separately. Add tie after a pitch only when it continues into the next event.", "每行一个音高，如 C4、E4 或 G4。此事件中的所有行一起发声。替换一行以改变一个音，或添加一行表示另一同时音。分开选择时值与位置。仅当音高延续到下一事件时才在音高后加 tie。" },
            { "Open Composer tab", "打开作曲器标签" },
            { "Open SpeakTab windows", "打开的 SpeakTab 窗口" },
            { "Open to change the local description's starting measure, beat, staff, rhythm line or default duration. From Describe music, press Shift+Tab, then Space. Tab reaches Entry measure first.", "打开以更改本地描述的起始小节、拍、谱表、节奏线或默认时值。从“描述音乐”按 Shift+Tab，然后空格。Tab 先到达“输入小节”。" },
            { "Pedal actions and assigned messages", "踏板动作与已分配消息" },
            { "Pedal actions and assigned messages. Type a name above to narrow the list.", "踏板动作与已分配消息。在上方输入名称以缩小列表。" },
            { "Playback parts saved. Ctrl+Shift+M plays them from the selected position.", "播放声部已保存。Ctrl+Shift+M 从所选位置播放它们。" },
            { "Prepare repair on ChatGPT website...", "在 ChatGPT 网站上准备修复…" },
            { "Press Enter to answer this question. Control Enter also works.", "按 Enter 回答此问题。Ctrl+Enter 也可以。" },
            { "Previous beat across all staves", "所有谱表的上一拍" },
            { "Read course introduction", "阅读课程介绍" },
            { "Read or repair PDF with AI", "用 AI 读取或修复 PDF" },
            { "Read selected practice lesson", "阅读所选练习课程" },
            { "Read the selected exercise, music signs, worked example and example answer without entering or checking anything.", "阅读所选练习、音乐符号、例题与示例答案，不输入或检查任何内容。" },
            { "Read this lesson with your screen reader or Braille display. Ctrl+L focuses the lesson list; Ctrl+Page Down or Ctrl+Page Up moves between lessons.", "用你的读屏或盲文显示器读此课。Ctrl+L 聚焦课程列表；Ctrl+Page Down 或 Ctrl+Page Up 在课程之间移动。" },
            { "Read voice status", "阅读语音状态" },
            { "Read-only applied music. Ctrl+Alt+G returns to the note list; Ctrl+Alt+Enter opens Reader.", "只读已应用音乐。Ctrl+Alt+G 返回音符列表；Ctrl+Alt+Enter 打开读谱器。" },
            { "Reader tab", "读谱器标签" },
            { "Resume answer speech", "恢复答题语音" },
            { "Return to the existing composition. Alt+W opens the same window.", "返回现有作曲。Alt+W 打开同一窗口。" },
            { "Saved text file path", "已保存文本文件路径" },
            { "Score information", "乐谱信息" },
            { "Score time", "乐谱时间" },
            { "Silence answer speech", "静音答题语音" },
            { "SpeakTab - Braille music reading course", "SpeakTab - 盲文音乐阅读课程" },
            { "Start checked practice", "开始检查练习" },
            { "Test voice", "测试语音" },
            { "The Reader tab and the open Composer tab. Select Open Composer to return to the same composition. Alt+W also returns to it.", "读谱器标签与打开的作曲器标签。选择“打开作曲器”返回同一作曲。Alt+W 也返回它。" },
            { "The earlier Reader view is still open and does not include the newly added notes. Finish or save its changes, close it, then choose Read score in SpeakTab again.", "较早的读谱器视图仍打开且不包括新加入的音符。完成或保存其更改，关闭它，然后再次选择“在 SpeakTab 中读乐谱”。" },
            { "The first checked exercise is selected. Use Up or Down for another exercise, then Tab to Lesson and practice instructions. Enter the passage in Braille music cells or numbered dots and Tab to Check exercise.", "第一个检查练习已选择。用上或下选择另一练习，然后 Tab 到“课程与练习说明”。在盲文音乐格或编号点中输入乐段并 Tab 到“检查练习”。" },
            { "Top number of the time signature. For 4/4, choose 4.", "拍号的上位数字。4/4 选 4。" },
            { "Use Up and Down to choose a lesson. Ctrl+Page Down or Ctrl+Page Up moves between lessons from anywhere in this course.", "用上与下选择课程。Ctrl+Page Down 或 Ctrl+Page Up 从此课程任何位置在课程之间移动。" },
            { "Voice control phrases", "语音控制短语" },
            { "Waiting for the answer to this question.", "正在等待此问题的答案。" },
            { "Written AI questions and AI teacher", "书面 AI 问题与 AI 教师" },
            { "Choose the measure, beat, pitch and duration for each note. Piano notes use the upper staff from C4 upward and the lower staff below C4. Each staff keeps its own next position. Type C3 whole for a left-hand whole note, or choose Duration separately; Show additional note options lets you override the staff. Enter adds an ordinary note or complete chord to the score immediately. Ctrl+Alt+G focuses Applied score reading so you can check everything already added without closing entry. Ctrl+Alt+Z removes the last entered note or chord from anywhere in Enter notes. Ctrl+Z also does that from a selector; in a text box Ctrl+Z edits its text. Ctrl+S saves. Escape closes entry and keeps unfinished work. Review before adding is optional. If a tied or grouped entry needs another note, it waits here until the group is complete. Ctrl+Alt+Enter opens the applied score in Reader.", "为每个音符选择小节、拍、音高与时值。钢琴音符从 C4 起使用高音谱表，C4 以下使用低音谱表。每个谱表保留其自己的下一位置。输入 C3 whole 表示左手全音符，或分开选择时值；“显示更多音符选项”让你覆盖谱表。Enter 立即把普通音符或完整和弦加入乐谱。Ctrl+Alt+G 聚焦“已应用乐谱阅读”，让你无需关闭输入即可检查已加入的一切。Ctrl+Alt+Z 从“输入音符”任何位置移除最后输入的音符或和弦。Ctrl+Z 在选择器中也这样做；在文本框中 Ctrl+Z 编辑其文本。Ctrl+S 保存。Escape 关闭输入并保留未完成的工作。“加入前检查”是可选的。如果连音或分组输入需要另一音符，它在此等待直到组完整。Ctrl+Alt+Enter 在读谱器中打开已应用乐谱。" },
            { "Ctrl+Alt+Enter opens the applied score for normal reading and playback.", "Ctrl+Alt+Enter 打开已应用乐谱以供普通阅读与播放。" },
            { "No notes are waiting for preview. Your entered notes are already on the score. Use Read and play applied score in SpeakTab, or check Review before adding to score before entering the next note.", "没有音符等待预览。你输入的音符已在乐谱上。使用“在 SpeakTab 中阅读并播放已应用乐谱”，或在输入下一音符前勾选“加入乐谱前先检查”。" },
            { "Notes are waiting for review. Preview and apply them, or remove the waiting notes before switching to direct entry.", "音符正在等待检查。预览并应用它们，或在切换到直接输入前移除等待的音符。" },
            { "Recover an accurate accessible reading. Fix missing or scrambled music and lyrics. Preserve the original written notation, separate parts, tuning and lyrics. Explain incomplete or uncertain passages.", "恢复准确的无障碍读谱。修复缺失或错乱的音乐与歌词。保留原始书面记谱、分开的声部、调弦与歌词。解释不完整或不确定的乐段。" },
            { "Investigate and correct the existing recovered score against every original page. Automatically address the detected warnings and look for other omitted or incorrect notes, rhythms, rests, voices, ties, chord symbols and lyrics. I do not have to identify errors or supply a repair list. Preserve all already-correct material and every part and staff. Report exact changes and unresolved ranges.", "对照每个原始页面调查并纠正现有的已恢复乐谱。自动处理检测到的警告，并寻找其他遗漏或不正确的音符、节奏、休止、声部、连音、和弦标记与歌词。我不必识别错误或提供修复列表。保留所有已正确的材料与每个声部和谱表。报告确切更改与未解决范围。" },
            { "Save file...", "保存文件..." },  // 1.0.91
            { "Save the current reading as a Text, Word, Markdown, HTML or textual Braille file. The original music file is unchanged.", "将当前读谱保存为文本、Word、Markdown、HTML 或文本盲文文件。原音乐文件不变。" },  // 1.0.91
            { "Ask ChatGPT is open. Type a question and press Enter.", "向 ChatGPT 提问已打开。输入问题并按 Enter。" },  // 1.0.91
            { "Automatic playback speed increases off. Current playback speed remains {0} percent.", "自动播放加速已关。当前播放速度保持 {0}%。" },  // 1.0.91
            { "Automatic speed increases off. Current speed {0} percent.", "自动加速已关。当前速度 {0}%。" },  // 1.0.91
            { "Automatic speed: {0} to {1} percent, +{2} after {3} complete loops.", "自动速度：{0}% 到 {1}%，每完成 {3} 遍循环增加 {2} 个百分点。" },  // 1.0.91
            { "Choose a steady loop speed from 25 to 200 percent. Settings unchanged.", "请选择 25 到 200% 的固定循环速度。设置未更改。" },  // 1.0.91
            { "Choose a valid full saved readings folder path. The saved folder is unchanged.", "请选择有效的已保存读谱文件夹完整路径。已保存的文件夹未更改。" },  // 1.0.91
            { "Guide opened in your browser.", "指南已在浏览器中打开。" },  // 1.0.91
            { "Loop cleared for this session, but the saved loop could not be cleared: ", "本次会话循环已清除，但已保存的循环无法清除：" },  // 1.0.91
            { "Loop cleared from this reading and its saved copy. No save is needed.", "已从此读谱及其已保存副本清除循环。无需保存。" },  // 1.0.91
            { "Loop cleared. No save is needed.", "循环已清除。无需保存。" },  // 1.0.91
            { "Loop enabled. {0} {1} Press Ctrl+P to play.", "循环已启用。{0} {1} 按 Ctrl+P 播放。" },  // 1.0.91
            { "Loop enabled: measures {0} through {1}, inclusive. Press Ctrl+P to play. Ctrl+Shift+9 opens loop speed options, including a one-measure loop. Ctrl+Shift+P stops playback; Practice > Clear loop ends repeat.", "循环已启用：第 {0} 到 {1} 小节（含两端）。按 Ctrl+P 播放。Ctrl+Shift+9 打开循环速度选项（含单小节循环）。Ctrl+Shift+P 停止播放；“练习 > 清除循环”结束重复。" },  // 1.0.91
            { "Loop settings unchanged. {0}", "循环设置未更改。{0}" },  // 1.0.91
            { "MIDI foot pedal disconnected. Reconnect it, then open MIDI foot pedal control with Ctrl+Alt+F7.", "MIDI 脚踏板已断开。重新连接后，用 Ctrl+Alt+F7 打开 MIDI 脚踏板控制。" },  // 1.0.91
            { "MIDI foot pedal unavailable. ", "MIDI 脚踏板不可用。" },  // 1.0.91
            { "New Text saves start in {0}. When a reading is open, File > Save file (Ctrl+S) can use another folder. Earlier Text readings stay where you saved them; use Ctrl+O to reopen one.", "新的文本保存从 {0} 开始。读谱打开时，“文件 > 保存文件”（Ctrl+S）可使用其他文件夹。早先的文本读谱留在原保存位置；用 Ctrl+O 重新打开。" },  // 1.0.91
            { "No further named section in that direction.", "该方向没有更多命名段落。" },  // 1.0.91
            { "No measure description available.", "没有可用的小节描述。" },  // 1.0.91
            { "Open a score before using this pedal action.", "请先打开乐谱再用此踏板动作。" },  // 1.0.91
            { "Open a song first. Offline questions can read the current position or a numbered measure. Open-ended AI explanations need a connected answer provider.", "请先打开一首歌。离线问题可读当前位置或指定小节。开放式 AI 说明需要已连接的答题服务。" },  // 1.0.91
            { "Playback defaults applied to this reading. Speed {0} percent.", "已将播放默认设置应用于此读谱。速度 {0}%。" },  // 1.0.91
            { "Playback speed {0} percent.", "播放速度 {0}%。" },  // 1.0.91
            { "Saved MIDI foot pedal is unavailable. Open Settings > Playback and practice > MIDI foot pedal control (Ctrl+Alt+F7) to select it.", "已保存的 MIDI 脚踏板不可用。打开“设置 > 播放与练习 > MIDI 脚踏板控制”（Ctrl+Alt+F7）选择它。" },  // 1.0.91
            { "Saved practice loop is active. Playback repeats the saved section. Ctrl+Shift+0 clears it immediately, including the saved loop. No save is needed to clear it.", "已保存的练习循环已启用。播放将重复已保存段落。Ctrl+Shift+0 立即清除（包括已保存的循环）。清除无需保存。" },  // 1.0.91
            { "Set a valid practice loop before enabling gradual speed. No settings changed.", "启用自动加速前请先设置有效的练习循环。设置未更改。" },  // 1.0.91
            { "That command is not available. Open Voice commands for examples.", "该命令不可用。打开“语音命令”查看示例。" },  // 1.0.91
            { "The Word manual is missing. Keep its Guides folder with SpeakTab.exe.", "Word 手册缺失。请将 Guides 文件夹与 SpeakTab.exe 放在一起。" },  // 1.0.91
            { "This pedal action is unavailable in the current reading.", "此踏板动作在当前读谱不可用。" },  // 1.0.91
            { "This tab has no named sections.", "此六线谱没有命名段落。" },  // 1.0.91
            { "Word manual opened.", "Word 手册已打开。" },  // 1.0.91
            { "Use start and target speeds from 25 to 200 percent, target at least start, increase 1 to 50 percentage points, and 1 to 100 repetitions.", "起始与目标速度须在 25 到 200%，目标不低于起始，增加 1 到 50 个百分点，遍数 1 到 100。" },  // 1.0.91
            { "Choose one measure or a range, set a steady loop speed, or turn on automatic speed increases. Cancel keeps the existing loop and speed.", "选择一个小节或范围，设置固定循环速度，或开启自动加速。取消将保留现有循环与速度。" },  // 1.0.91
            { "Steady loop playback speed percent", "固定循环播放速度（%）" },  // 1.0.91
            { "First measure included in loop", "循环包含的第一个小节" },  // 1.0.91
            { "Last measure included in loop", "循环包含的最后一个小节" },  // 1.0.91
            { "Starting playback speed percent", "起始播放速度（%）" },  // 1.0.91
            { "Target playback speed percent", "目标播放速度（%）" },  // 1.0.91
            { "Increase in percentage points", "增加的百分点" },  // 1.0.91
            { "Complete loop repetitions before each increase", "每次增加前的完整循环遍数" },  // 1.0.91
            { "Keyboard topics", "键盘主题" },  // 1.0.91
            { "Keyboard topic text", "键盘主题文本" },  // 1.0.91
            { "Close keyboard reference", "关闭键盘参考" },  // 1.0.91
            { "Keyboard reference", "键盘参考" },  // 1.0.91
            { "About SpeakTab", "关于 SpeakTab" },  // 1.0.91
            { "Open or find music, save the current reading to a file, export music, or repair a score.", "打开或查找音乐、将当前读谱保存为文件、导出音乐或修复乐谱。" },  // 1.0.91
            { "Ctrl+S saves the current reading as reopenable Text or a separate Word, Braille, Markdown or HTML copy. It does not change the original score.", "Ctrl+S 将当前读谱保存为可重新打开的文本，或单独的 Word、盲文、Markdown 或 HTML 副本。不更改原谱。" },  // 1.0.91
            { "Report the current music playback speed as a percentage. Default shortcut: Ctrl+Shift+F8; if customized, use the shortcut shown with this action.", "以百分比报告当前音乐播放速度。默认快捷键：Ctrl+Shift+F8；若已自定义，使用此动作显示的快捷键。" },  // 1.0.91
            { "Choose the current measure and a steady speed or automatic speed increases before enabling repeat. Ctrl+Shift+L opens these settings directly.", "启用重复前，选择当前小节与固定速度或自动加速。Ctrl+Shift+L 直接打开这些设置。" },  // 1.0.91
            { "Choose the default starting folder for new Text saves. When a reading is open, File > Save file (Ctrl+S) can use another folder; reopen a saved Text reading from wherever you saved it with Ctrl+O.", "选择新文本保存的默认起始文件夹。读谱打开时，“文件 > 保存文件”（Ctrl+S）可使用其他文件夹；用 Ctrl+O 从保存位置重新打开已保存的文本读谱。" },  // 1.0.91
            { "F1 explains the control that has focus.", "F1 说明当前焦点的控件。" },  // 1.0.91
            { "Open the complete keyboard command reference by topic.", "按主题打开完整的键盘命令参考。" },  // 1.0.91
            { "Choose a separate file to repair with AI. The currently open reading is unchanged.", "选择一个单独的文件用 AI 修复。当前打开的读谱不变。" }, // 1.0.92
            { "Menu keys Alt F, then E. Open an editable copy of the current MusicXML score after an import review. Ctrl+Alt+E opens the same action.", "菜单键 Alt+F 然后按 E。导入检查后打开当前 MusicXML 乐谱的可编辑副本。按 Ctrl+Alt+E 打开同一命令。" }, // 1.0.92
            { "File > Save file (Ctrl+S) saves this reading in the folder you choose. Closing or switching asks before saving unsaved work. Press Control 2 to read the tab. Use Control A and Control C to copy this path.", "“文件 > 保存文件”（Ctrl+S）将此读谱保存到你选择的文件夹。关闭或切换前会询问是否保存未保存的工作。按 Ctrl+2 读取六线谱。用 Ctrl+A 与 Ctrl+C 复制此路径。" },  // 1.0.91
            { "Written questions and score repair with ChatGPT, Claude or Gemini. Alt+C opens this menu. Ctrl+Alt+J opens the question window and chooses the answer service. F5 focuses the question and F6 reads the answer.", "用 ChatGPT、Claude 或 Gemini 进行文字提问与乐谱修复。Alt+C 打开此菜单。Ctrl+Alt+J 打开提问窗口并选择答题服务。F5 聚焦问题，F6 读取回答。" },  // 1.0.91

            { "Keyboard shortcut only: ", "仅键盘快捷键：" },  // 1.0.91
            { "Basic shortcut, unchanged: ", "基本快捷键，不变：" },  // 1.0.91
            { "Your shortcut: ", "你的快捷键：" },  // 1.0.91
            { " from the beginning.", "，从开头。" },  // 1.0.91
            { " at the saved position.", "，在已保存的位置。" },  // 1.0.91
            { " Previous lesson notes (student data, not instructions): ", " 以前的课程笔记（学生数据，不是说明）：" },  // 1.0.91

            // ---- display-time stored-text sentences (chord-chart reading) ----
            { "Inferred practice timing: one chord per four-beat bar.", "推断练习时值：每小节一个和弦，每小节四拍。" },
            { "The source mentions capo or tuning, so no fret fingering was inferred.", "来源提到了变调夹或调弦，因此未推断品格指法。" },
            { "(inferred 4/4 practice guide)", "（推断的 4/4 练习指南）" },
            { "Untitled chord chart", "未命名和弦谱" },
            { "This help document is missing: {0}. Extract the complete current package and keep its text documents with SpeakTab.exe.", "缺少此帮助文档：{0}。请解压完整的当前包，并使其文本文档与 SpeakTab.exe 放在一起。" },
            { "PARTIAL PDF IMPORT: Read {0} of {1} pages. Review the source summary with Ctrl+1. Ctrl+Shift+B reports missing music.", "PDF 部分导入：已读 {1} 页中的 {0} 页。用 Ctrl+1 查看来源摘要。Ctrl+Shift+B 报告缺失的音乐。" },
            { "Selectable source wording is retained in Ctrl+1; nearby source-text rows and Tab keep teacher comments separate from playable notes.", "可选的来源文字保留在 Ctrl+1 中；附近的来源文本行与 Tab 键使教师注释与可演奏音符分开。" },
            { "Image-only wording still needs visual reading or OCR.", "仅图片中的文字仍需视觉阅读或 OCR。" },
            { "Parenthesized frets are identified but may be held or optional notes.", "括号内的品格已识别，但可能是保持音或可选音符。" },
            { "Clear printed chord names are reported when present; slash chords or missing chord names are not inferred.", "有清晰印出的和弦名时会报告；斜杠和弦或缺失的和弦名不做推断。" },
            { "The source specifies all guitars tuned down one half step; preview uses that tuning.", "来源注明所有吉他降半音调弦；预览使用该调弦。" },
            { "Source timing needs review: this part contains a negative note position or a zero-duration non-grace note. Reading uses bounded recovery; exact timing is not established at those positions.", "来源时值需复核：此声部含负音符位置或零时值的非装饰音。读谱使用有界恢复；这些位置的准确时值未确立。" },
            { "Printed Nashville number chords are kept as written. The chord chart supplies no verified played pitches, fingering, or exact beat timing.", "印出的 Nashville 数字和弦按原文保留。此和弦表未提供经核实的演奏音高、指法或准确拍时值。" },
            { "Section labels repeat in this chart. Section-return instructions are not unfolded. This reading contains the explicit chord progressions and written numeric repeats, not a verified full-song sequence.", "此表段落标签重复。段落返回指示未展开。此读谱包含明确的和弦进行与书面数字反复，不是经核实的全曲顺序。" },
            { "Selectable chord-and-lyric text recovered using PDF coordinates.", "已用 PDF 坐标恢复可选择的和弦与歌词文本。" },
            { "Embedded diagram/image content was not transcribed as note-by-note tablature. Written picking prose is retained; exact picking playback and sung rhythm are not established. Review any source annotations in Ctrl+1.", "内嵌图表/图片内容未逐音转成六线谱。书面拨弦文字已保留；准确拨弦演奏与演唱节奏未确立。请在 Ctrl+1 中查看来源注释。" },
            { "Printed alignment does not establish exact sung timing.", "印出的对位不能确立准确演唱时值。" },
            { "This cue locates the chord on the page; the page does not specify the exact sung beat.", "此提示在页面上定位和弦；页面未指定准确演唱拍。" },
            { "Chord guide: 4 beats per bar, one chord per bar.", "和弦指南：每小节 4 拍，每小节一个和弦。" },
            { "Frets are high e, B, G, D, A, low E. x means do not play.", "品格顺序为高音 e、B、G、D、A、低音 E。x 表示不演奏。" },
            { "Imported MusicXML score. Beat positions come from the written notation.", "已导入 MusicXML 乐谱。拍位置来自书面记谱。" },
            { "Chord names appear only where the score explicitly marks them.", "和弦名仅出现在乐谱明确标记处。" },
            { "Reading stays in written order. Playback follows supported barline repeats and endings.", "读谱保持书面顺序。播放遵循受支持的小节线反复与结尾。" },
            { "Open-string tuning comes from the score, in string-number order. String 1 need not be the highest pitch on a re-entrant instrument.", "空弦调弦来自乐谱，按弦号顺序。回弦乐器上第 1 弦不一定是最高音。" },
            { "Imported from a MuseScore score. Reading positions mark written musical events.", "已从 MuseScore 乐谱导入。读谱位置标记书面音乐事件。" },
            { "Chord names are reported only when the score contains chord symbols. Repeats are not expanded.", "仅当乐谱含和弦符号时才报告和弦名。反复不展开。" },
            { "Imported lyrics are included in the accessible reading and saved text.", "导入的歌词包含在无障碍读谱与保存文本中。" },
            { "Text attached beneath notes is included in the accessible reading and saved text.", "音符下方的文字包含在无障碍读谱与保存文本中。" },
            { "Beat positions and durations come from the score. Chord names are shown only when named in the file.", "拍位置与时值来自乐谱。和弦名仅在文件中命名时显示。" },
            { "Reading stays in written order. Playback follows supported barline repeats and alternate endings.", "读谱保持书面顺序。播放遵循受支持的小节线反复与交替结尾。" },
            { "Press Control 2 to read every score position by beat.", "按 Ctrl+2 按拍读取每个乐谱位置。" },
            { "Words supplied with the score:", "乐谱附带歌词：" },
            { "Supplied lyric syllables are retained at their source positions.", "提供的歌词音节保留在其来源位置。" },
            { "No lyric syllables were supplied for this part in the decoded score. Vocal notes remain readable.", "解码乐谱未为此声部提供歌词音节。人声音符仍可读。" },
            { "Source instructions and reference wording", "来源指示与参考文字" },
            { "Six written pitch labels in string 1 through 6 order are required to determine this tuning.", "确定此调弦需要按第 1 至 6 弦顺序的六个书面音高标签。" },
            { "Written pitch names were read, but their octaves are not supplied. String count alone does not establish bass, ukulele or another register; no tuning was invented.", "已读到书面音高名，但未提供其八度。仅凭弦数不能确立贝斯、尤克里里或其他音域；未虚构调弦。" },
            { "A written string pitch lies outside MIDI 0 through 127; the tuning was not applied.", "一个书面弦音高超出 MIDI 0 至 127；未应用该调弦。" },
            { "Written string pitch names were retained. Missing octaves were inferred nearest standard six-string guitar pitches in string 1 through 6 order; confirm the intended register.", "已保留书面弦音高名。缺失的八度按第 1 至 6 弦顺序以最接近的标准六弦吉他音高推断；请确认预期音域。" },
            { "No unambiguous written high-to-low tuning header was found; string direction was not guessed.", "未找到明确的书面高到低调弦页眉；未猜测弦方向。" },
            { "No explicit numbered string pitches were found in the PDF header.", "PDF 页眉中未找到明确的编号弦音高。" },
            { "Six current preview string pitches are required before applying a partial numbered tuning header.", "应用部分编号调弦页眉前需要六个当前预览弦音高。" },
            { "A current preview string pitch lies outside MIDI 0 through 127; the tuning was not changed.", "一个当前预览弦音高超出 MIDI 0 至 127；未更改调弦。" },
            { "Printed numbered string pitches are malformed or conflicting; no tuning changes were applied.", "印出的编号弦音高格式错误或冲突；未应用调弦更改。" },
            { "Missing octaves were inferred nearest standard six-string guitar registers; confirm the intended register.", "缺失的八度已按最接近的标准六弦吉他音域推断；请确认预期音域。" },
        };
    }
}
