. ./_chk/ui.ps1
$p=Start-App (gi WPF-MOBILE-CHAT-WB/bin/Release/WPF-MOBILE-CHAT-WB.exe).FullName; $w=Win $p; Shot start
$t=Find $w 't2' 'id'; $t.SetFocus(); [M]::SetForegroundWindow($p.MainWindowHandle)|Out-Null; $t.SetFocus(); Keys 'what is your name{ENTER}'; Start-Sleep 4; $x=Texts $w; "$x"; Check ($x -like '*My name is*') 'bot answers'
$t.SetFocus(); Keys 'hello'; ClickAt (Find $w 'SendBtn' 'id'); Start-Sleep 2; $x2=Texts $w; Check ($x2.Length -gt $x.Length+8) 'send picture works'; "$x2"; Shot end; Check (!$p.HasExited) 'still running'; Done
