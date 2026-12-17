using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Reflection;
using LibraryManagementSystem.UI.Authentication;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Models;
using W=System.Windows.Controls;

static class PasswordSmoke
{
    static T Get<T>(object o,string key)=>(T)o.GetType().GetField(key,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(o);
    static void Check(bool ok,string label){
        if(!ok)throw new Exception(label);
        Console.WriteLine("PASS "+label);
    }
    static void Click(W.Button b)=>b.RaiseEvent(new System.Windows.RoutedEventArgs(W.Button.ClickEvent));
    [STAThread] static int Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        try {
            Check(AuthenticationService.IsUniversityEmail("s.ochavillo.146096.tc@umindanao.edu.ph") &&
                AuthenticationService.IsUniversityEmail("Member@UMINDANAO.EDU.PH"),"UM addresses accepted");
            foreach(var bad in new[]{"", "abc", "user@gmail.com", "@umindanao.edu.ph",
                "user@umindanao.edu.ph.example", "first last@umindanao.edu.ph", "a@@umindanao.edu.ph"})
                Check(!AuthenticationService.IsUniversityEmail(bad),"invalid email rejected");
            using(var login=new LoginForm()){
                Check(Get<Label>(login,"emailLabel").Text=="UM email","email label");
                Check(!login.Controls.OfType<Label>().Any(l=>l.Text.Contains("MySQL")),"clean sign-in");
            }
            App.Auth.Login("librarian@library.test","Preview123!");
            var member=new MemberDetails{FullName="Test Member",MemberId="100001",MemberType="Student",
                Email="new@library.test",Registered=DateTime.Today.ToString("yyyy-MM-dd"),
                Expires=DateTime.Today.AddYears(1).ToString("yyyy-MM-dd")};
            var temp=App.Member.SaveMember(member);
            Check(App.Auth.Login(member.Email,temp).Temporary,"temporary account");
            using(var screen=new LoginForm(true))
            using(var backdrop=new Form {FormBorderStyle=FormBorderStyle.None,StartPosition=FormStartPosition.CenterScreen,
                ClientSize=new Size(1120,630),BackColor=screen.BackColor})
            using(var timer=new Timer{Interval=500})
            {
                int ticks=0;
                Exception failed=null;
                timer.Tick+=(sender,args)=>{
                    try {
                        if(++ticks>90)throw new Exception("timeout");
                        if(ticks==1 && backdrop.Visible){
                            backdrop.SetBounds(screen.Left-221,screen.Top-20,894,576);
                            var art=Get<Form>(screen,"mascotWindow");
                            art.TopMost=true;
                            art.BringToFront();
                            Get<LoginFieldsWindow>(screen,"fields").Topmost=true;
                        }
                        if(ticks!=2)return;
                        var fields=Get<LoginFieldsWindow>(screen,"fields");
                        var buttons=Get<W.Canvas>(fields,"canvas").Children.OfType<W.Button>().ToArray();
                        var first=Get<W.PasswordBox>(fields,"firstSecret");
                        var repeat=Get<W.PasswordBox>(fields,"secret");
                        var feedback=Get<W.TextBlock>(fields,"feedback");
                        Check(fields.IsVisible && buttons.Length==3 && screen.ClientSize==new Size(653,536),"screen and actions");
                        Check((string)buttons[2].Content=="Sign in" && W.Canvas.GetTop(buttons[2])==416,"sign-in action");
                        foreach(string key in new[]{"illustration","seal"}){
                            var p=Get<PictureBox>(screen,key);
                            Console.WriteLine(key+" "+p.Image.Size+" "+p.Bounds);
                        }
                        if(Environment.GetEnvironmentVariable("PASSWORD_RENDER")=="1"){
                            using(var bmp=new Bitmap(854,536)){
                                using(var g=Graphics.FromImage(bmp))g.CopyFromScreen(screen.Left-201,screen.Top,0,0,bmp.Size);
                                bmp.Save("obj/password-check.png",System.Drawing.Imaging.ImageFormat.Png);
                            }
                        }
                        first.Password="short";
                        Click(buttons[2]);
                        Check(feedback.Text.Contains("10"),"short password");
                        first.Password="NewPassword123!";
                        repeat.Password="mismatch";
                        Click(buttons[2]);
                        Check(feedback.Text.Contains("match"),"mismatch");
                        Click(buttons[0]);
                        Check(!first.IsVisible && repeat.IsVisible && fields.NewPassword=="NewPassword123!","first eye");
                        Click(buttons[0]);
                        repeat.Password=first.Password;
                        Click(buttons[1]);
                        Check(!repeat.IsVisible && first.IsVisible && fields.Password==first.Password,"second eye");
                        Click(buttons[2]);
                    }catch(Exception e){failed=e;timer.Stop();screen.Close();}
                };
                if(Environment.GetEnvironmentVariable("PASSWORD_RENDER")=="1"){
                    // Contrasting shapes behind the test window make desktop blur visible.
                    backdrop.BackColor=Color.FromArgb(38,38,38);
                    backdrop.Paint+=(s,e)=>{
                        e.Graphics.FillEllipse(Brushes.Gray,460,-120,400,620);
                        e.Graphics.FillEllipse(Brushes.Black,550,30,165,390);
                    };
                    backdrop.TopMost=true;
                    backdrop.Show();
                    screen.Owner=backdrop;
                    screen.TopMost=true;
                }
                timer.Start();
                var result=screen.ShowDialog();
                timer.Stop();
                if(failed!=null)throw failed;
                Check(result==DialogResult.OK && !App.Auth.Current.Temporary,"saved");
            }
            Check(!App.Auth.Login(member.Email,"NewPassword123!").Temporary,"sign in with replacement");
            return 0;
        }catch(Exception e){Console.WriteLine(e);return 1;}
    }
}
