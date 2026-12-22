using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;
class Petlya:Form {
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [STAThread] static void Main(string[] args){
 SetProcessDPIAware();Application.EnableVisualStyles();Application.Run(new Petlya(args.Length>0 && args[0]=="--test"));}
 WebView2 web=new WebView2();
 Petlya(bool test){
 Text="Петля  •  GIF-студия"; Width=1120;Height=830; MinimumSize=new Size(500,420);StartPosition=FormStartPosition.CenterScreen;
 Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 BackColor=Color.FromArgb(17,17,25);web.DefaultBackgroundColor=BackColor;web.Dock=DockStyle.Fill;Controls.Add(web);
 if(test){Opacity=0;ShowInTaskbar=false;}
 Shown+=async delegate{
 try{
 string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Petlya","Profile");
 var env=await CoreWebView2Environment.CreateAsync(null,folder);
 await web.EnsureCoreWebView2Async(env);
 var core=web.CoreWebView2;
 core.NewWindowRequested+=(s,e)=>{e.Handled=true;Uri u;if(Uri.TryCreate(e.Uri,UriKind.Absolute,out u)&&u.Scheme=="https")System.Diagnostics.Process.Start(u.AbsoluteUri);};
 core.NavigationStarting+=(s,e)=>{if(!e.Uri.StartsWith("data:")&&e.Uri!="about:blank"&&!e.Uri.StartsWith("blob:"))e.Cancel=true;};
 if(test)core.NavigationCompleted+=async(s,e)=>{
 var result=await core.ExecuteScriptAsync("(()=>{document.getElementById('videoTab').click();return [document.querySelectorAll('#topics button').length,!document.getElementById('editor').hidden,typeof encoder]})()");
 File.WriteAllText("result.txt",result);Close();};
 using(var reader=new StreamReader(typeof(Petlya).Assembly.GetManifestResourceStream("ui")))core.NavigateToString(reader.ReadToEnd());
 }catch(Exception ex){if(test)File.WriteAllText("result.txt",ex.ToString());else MessageBox.Show(ex.Message,"Петля");Close();}
 };
 }
}
