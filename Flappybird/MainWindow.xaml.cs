using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Flappybird
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {


        private List<string> backgrounds = new List<string>() { "Plains", "Desert", "Rainforest", "Ice" };
        private Random rnd;
        private int tickCount;
        private int fallSpeed;
        private bool lost = false;
        private bool rain = false;
        private int score;
        private List<Image> toBeRemoved;

        private Stopwatch sw;
        private bool fog = false;

        private int jumpStrength;

        private int flip;
        private int goingUp;
        private int weatherLength = 0;
        private double accumulator;

        TimeSpan lastTime;

        public MainWindow()
        {
            InitializeComponent();

            lbx_backgroundselect.ItemsSource = backgrounds;
            lbx_backgroundselect.SelectedItem = backgrounds[0];
            tickCount = 0;
            fallSpeed = 1;
            flip = 0;
            goingUp = 0;
            jumpStrength = 20;

            accumulator = 0;

            lastTime = TimeSpan.Zero;

            rnd = new Random();

            sw = new Stopwatch();

            sw.Start();

        }

        private void Render(object? sender, EventArgs e)
        {
            TimeSpan now = sw.Elapsed;
            
            double time = (now - lastTime).TotalMilliseconds;

            if (time > 30)
            {
                time = 30;
            }

            accumulator += time;

            while(accumulator >= 1000 / 60.0)
            {
                Tick();
                accumulator -= (1000 / 60.0);

            }

            lastTime = now;
        }

        private void Tick()
        {
            

            if (rain)
            {
                if (tickCount % 2 == 0)
                {
                    Image raindrop = new Image
                    {
                        Source = new BitmapImage(new Uri("./Images/raindrop.png", UriKind.Relative)),
                        Width = 15,
                        Height = 25,
                        Stretch = Stretch.Fill
                    };
                    Canvas.SetLeft(raindrop, rnd.Next(0, 800));
                    Panel.SetZIndex(raindrop, 1);

                    Rain_path.Children.Add(raindrop);
                    Canvas.SetTop(raindrop, 0);

                }

                foreach (Image i in Rain_path.Children)
                {
                    Canvas.SetTop(i, Canvas.GetTop(i) + 5);
                }

                if (rnd.Next(0, 1250) == 1 && weatherLength <= 0)
                {
                    rain = false;
                    jumpStrength = 20;
                    foreach (Image i in Rain_path.Children)
                    {
                        toBeRemoved.Add(i);
                    }
                    foreach (Image i in toBeRemoved)
                    {
                        Rain_path.Children.Remove(i);
                    }
                    toBeRemoved.Clear();
                }
            }
            else
            {
                if (!fog && rnd.Next(0, 2500) == 1)
                {
                    rain = true;
                    weatherLength = 500;
                    jumpStrength = 13;
                }
            }
            if (!rain && rnd.Next(0, 2500) == 1)
            {
                grd_fog.Visibility = Visibility.Visible;
                weatherLength = 500;
                fog = true;
            }
            if (fog && rnd.Next(0, 1250) == 1 && weatherLength <= 0)
            {
                grd_fog.Visibility = Visibility.Collapsed;
                fog = false;
            }
            weatherLength--;
            
            tickCount++;
            lb_Bird.Focus();

            lb_score.Content = $"Score: {score / 30}";



            if (Canvas.GetLeft(img_background2) == 0)
            {
                Canvas.SetLeft(img_background, 0);
                Canvas.SetLeft(img_background2, 800);

            }


            Canvas.SetLeft(img_background2, Canvas.GetLeft(img_background2) - 0.5);
            Canvas.SetLeft(img_background, Canvas.GetLeft(img_background) - 0.5);

            if (flip > 0)
            {
                bird_rotation.Angle += 15;
                flip--;
            }

            if (Canvas.GetTop(lb_Bird) <= -15)
            {

                Lose();
                Pipe_path.Children.Clear();


            }
            else if (Canvas.GetTop(lb_Bird) >= Bird_path.ActualHeight - 20)
            {

                Lose();
                Pipe_path.Children.Clear();

            }
            else
            {


                Canvas.SetTop(lb_Bird, Canvas.GetTop(lb_Bird) + fallSpeed);
                if (goingUp > 0)
                {
                    Canvas.SetTop(lb_Bird, Canvas.GetTop(lb_Bird) - goingUp / 2);
                    goingUp--;
                }
                if (tickCount % 4 == 0)
                {
                    fallSpeed++;
                }

                if (tickCount % 60 == 0)
                {
                    Create_Pipes();
                }
                toBeRemoved = new List<Image>();
                foreach (Image p in Pipe_path.Children)
                {
                    if (Canvas.GetLeft(p) < -45)
                    {
                        toBeRemoved.Add(p);
                    }
                    Canvas.SetLeft(p, Canvas.GetLeft(p) - 5);
                    if (Canvas.GetLeft(p) >= 10 && Canvas.GetLeft(p) <= 80)
                    {
                        if (Canvas.GetBottom(p) == 0) //lenti
                        {
                            //Trace.WriteLine(Canvas.GetTop(lb_Bird);
                            if ((p.Height) + Canvas.GetTop(lb_Bird) + lb_Bird.Height >= Pipe_path.ActualHeight + 15)
                            {
                                Lose();



                            }
                        }
                        else //fenti
                        {
                            if (p.Height - 15 >= Canvas.GetTop(lb_Bird))
                            {
                                Lose();
                            }
                        }
                        score++;
                    }
                }
                foreach (Image r in toBeRemoved)
                {
                    Pipe_path.Children.Remove(r);
                }
                toBeRemoved.Clear();
                if (lost)
                {
                    Pipe_path.Children.Clear();
                    lost = false;
                }
            }
        }



        private void lb_Bird_KeyDown(object sender, KeyEventArgs e)
        {
            Random rnd = new Random();
            if (e.Key == Key.Space)
            {
                goingUp = jumpStrength;
                fallSpeed = 1;

                if (rnd.Next(0, 10) == 1)
                {
                    flip += 24;
                }

            }
        }


        private void Create_Pipes()
        {
            rnd = new Random();
            Image pipeBottom = new Image();
            Image pipeTop = new Image();

            pipeBottom.Source = new BitmapImage(new Uri("/Images/pipe.png", UriKind.Relative));
            pipeTop.Source = new BitmapImage(new Uri("/Images/pipe.png", UriKind.Relative));

            int topPipeHeight = rnd.Next(30, 180);
            int bottomPipeHeight = (int)((Pipe_path.ActualHeight - topPipeHeight) - lb_Bird.Height - rnd.Next(110, 190));

            pipeBottom.Height = bottomPipeHeight;
            pipeTop.Height = topPipeHeight;


            pipeBottom.Stretch = Stretch.Fill;
            pipeTop.Stretch = Stretch.Fill;

            pipeBottom.Width = 50;
            pipeTop.Width = 50;

            Pipe_path.Children.Add(pipeBottom);
            Pipe_path.Children.Add(pipeTop);

            Canvas.SetLeft(pipeBottom, 800);
            Canvas.SetLeft(pipeTop, 800);

            Canvas.SetBottom(pipeBottom, 0);



        }

        private void btn_start_Click(object sender, RoutedEventArgs e)
        {
            btn_start.Visibility = Visibility.Collapsed;
            txbl_GameTitle.Visibility = Visibility.Collapsed;
            lbx_backgroundselect.Visibility = Visibility.Collapsed;
            lbl_forbackground.Visibility = Visibility.Collapsed;
            lb_Bird.Visibility = Visibility.Visible;
            img_background.Visibility = Visibility.Visible;
            img_background2.Visibility = Visibility.Visible;
            switch (lbx_backgroundselect.SelectedIndex)
            {
                case 0:
                    img_background.Source = new BitmapImage(new Uri("/Images/plains.jpg", UriKind.Relative));
                    img_background2.Source = new BitmapImage(new Uri("/Images/plains.jpg", UriKind.Relative));

                    break;
                case 1:
                    img_background.Source = new BitmapImage(new Uri("/Images/desert.jpg", UriKind.Relative));
                    img_background2.Source = new BitmapImage(new Uri("/Images/desert.jpg", UriKind.Relative));


                    break;
                case 2:
                    img_background.Source = new BitmapImage(new Uri("/Images/rainforest.jpg", UriKind.Relative));
                    img_background2.Source = new BitmapImage(new Uri("/Images/rainforest.jpg", UriKind.Relative));


                    break;
                case 3:
                    img_background.Source = new BitmapImage(new Uri("/Images/iceberg.jpg", UriKind.Relative));
                    img_background2.Source = new BitmapImage(new Uri("/Images/iceberg.jpg", UriKind.Relative));


                    break;
            }

            //CompositionTarget.Rendering += Tick;
            CompositionTarget.Rendering += Render;



        }
        private void Lose()
        {
            MessageBox.Show("Meghaltál", "Vesztes");

            //CompositionTarget.Rendering -= Tick;
            CompositionTarget.Rendering -= Render;

            btn_start.Visibility = Visibility.Visible;
            txbl_GameTitle.Visibility = Visibility.Visible;
            lbx_backgroundselect.Visibility = Visibility.Visible;
            lbl_forbackground.Visibility = Visibility.Visible;
            lb_Bird.Visibility = Visibility.Collapsed;
            Canvas.SetTop(lb_Bird, 50);
            img_background.Visibility = Visibility.Collapsed;
            img_background2.Visibility = Visibility.Collapsed;
            tickCount = 0;
            fallSpeed = 1;
            flip = 0;
            goingUp = 0;
            jumpStrength = 20;
            
            score = 0;

            Canvas.SetLeft(img_background, 0);
            Canvas.SetLeft(img_background2, 800);

            Rain_path.Children.Clear();

            grd_fog.Visibility = Visibility.Collapsed;

            lost = true;

            rain = false;
            fog = false;

        }
    }
}