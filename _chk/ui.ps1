Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes,System.Windows.Forms,System.Drawing
Add-Type @"
using System; using System.Runtime.InteropServices;
public class M { [DllImport("user32.dll")] public static extern bool SetCursorPos(int x,int y); [DllImport("user32.dll")] public static extern void mouse_event(uint f,uint x,uint y,uint d,int e); [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);}
"@
$AE=[System.Windows.Automation.AutomationElement]; $TS=[System.Windows.Automation.TreeScope]
New-Item -ItemType Directory -Force _shots | Out-Null
$script:n=0; $script:fail=0
function Check($ok,$what){ if($ok){"PASS $what"}else{"FAIL $what";$script:fail++} }
function Start-App($exe,$argList){ $env:DOTNET_ROLL_FORWARD='Major'; $wd=Split-Path $exe; if($argList){$p=Start-Process $exe -ArgumentList $argList -PassThru -WorkingDirectory $wd}else{$p=Start-Process $exe -PassThru -WorkingDirectory $wd}
 for($i=0;$i -lt 60;$i++){ Start-Sleep -Milliseconds 500; $p.Refresh(); if($p.HasExited){"FAIL exited code $($p.ExitCode)";$script:fail++;break}; if($p.MainWindowHandle -ne 0){break} }; Start-Sleep 2; return $p }
function Win($p){ $p.Refresh(); $AE::FromHandle($p.MainWindowHandle) }
function PWins($p){ $c=New-Object System.Windows.Automation.PropertyCondition($AE::ProcessIdProperty,$p.Id); $AE::RootElement.FindAll($TS::Children,$c) }
function Find($w,$v,$by='any'){ $a=New-Object System.Windows.Automation.PropertyCondition($AE::NameProperty,$v); $b=New-Object System.Windows.Automation.PropertyCondition($AE::AutomationIdProperty,$v); $c=New-Object System.Windows.Automation.OrCondition($a,$b); if($by -eq 'id'){$c=$b}; $w.FindFirst($TS::Descendants,$c) }
function Press($e){ if(!$e){"FAIL element missing";$script:fail++;return}; $e.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke(); Start-Sleep -Milliseconds 120 }
function ClickAt($e){ if(!$e){"FAIL element missing";$script:fail++;return}; $r=$e.Current.BoundingRectangle; [M]::SetCursorPos([int]($r.X+$r.Width/2),[int]($r.Y+$r.Height/2))|Out-Null; Start-Sleep -Milliseconds 150; [M]::mouse_event(2,0,0,0,0); [M]::mouse_event(4,0,0,0,0); Start-Sleep -Milliseconds 400 }
function Val($e){ $o=$null; if($e.TryGetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern,[ref]$o)){$o.Current.Value}else{$e.Current.Name} }
function SetVal($e,$t){ $e.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).SetValue($t); Start-Sleep -Milliseconds 200 }
function Texts($w){ $c=New-Object System.Windows.Automation.PropertyCondition($AE::ControlTypeProperty,[System.Windows.Automation.ControlType]::Text); ($w.FindAll($TS::Descendants,$c)|%{$_.Current.Name}) -join ' | ' }
function Shot($name){ $b=[System.Windows.Forms.Screen]::PrimaryScreen.Bounds; $m=New-Object Drawing.Bitmap $b.Width,$b.Height; $g=[Drawing.Graphics]::FromImage($m); $g.CopyFromScreen(0,0,0,0,$m.Size); $m.Save("$pwd/_shots/$name.png"); $g.Dispose(); $m.Dispose() }
function Keys($t){ [System.Windows.Forms.SendKeys]::SendWait($t); Start-Sleep -Milliseconds 400 }
function Done(){ "RESULT failures=$script:fail" }
