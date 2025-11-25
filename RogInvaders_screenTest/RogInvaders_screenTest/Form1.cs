using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RogInvaders_screenTest
{
    public partial class Form1 : Form
    {
        Graphics GRATemp = null;
        Rectangle RECTemp;
        Brush BRUColour1 = new SolidBrush(Color.White);
        Brush BRUColour2 = new SolidBrush(Color.Blue);
        Brush BRUColour3 = new SolidBrush(Color.LightBlue);
        Brush BRUColour4 = new SolidBrush(Color.Teal);
        Pen PENColour1 = new Pen(Color.White);
        Pen PENColour2 = new Pen(Color.Blue);
        Pen PENColour3 = new Pen(Color.LightBlue);
        Pen PENColour4 = new Pen(Color.Navy);
        Color CLRTemp = Color.Transparent;
        Bitmap BMPTemp1 = null;
        Bitmap BMPTemp2 = null;

        int intYouLoseAni = 1;

        Timer TMRYouLose = new Timer();
        Timer TMRYouWin = new Timer();
        Timer TMRGameOver = new Timer();
        Timer TMRPlayAgain = new Timer();
        Timer TMRImage1 = new Timer();
        Timer TMRImage2 = new Timer();

        Timer TMRTest = new Timer();
        int intCount = 0;
        int intRepeat = 0;

        int intX = 0;
        int intY = 0;

        public Form1()
        {
            InitializeComponent();
        }

        //*****timer events*
        private void TMRImage1_Tick(object sender, EventArgs e)
        {
            Random rndNum = new Random();
            int intNum = 0;

            //bool IsImageAllBlack()
            //{
            //    int intX = 0;
            //    int intY = 0;
            //    bool blnCont = true;
            //    bool blnAllBlack = true;

            //    while (blnCont)
            //    {
            //        if (BMPTemp1.GetPixel(intX, intY) != Color.Black)
            //        {
            //            blnCont = false;
            //            blnAllBlack = false;
            //        }

            //        intX++;

            //        if (intX >= BMPTemp1.Width)
            //        {
            //            intX = 0;
            //            intY++;

            //            if (intY >= BMPTemp1.Height)
            //            {
            //                blnCont = false;
            //            }
            //        }
            //    }

            //    return blnAllBlack;
            //}




            for (intNum =0; intNum < 10000;intNum++)
            { 
                intX = Math.Abs(rndNum.Next(this.PICImage1.Width));
                intY = Math.Abs(rndNum.Next(this.PICImage1.Height));

                //get pixel colour
                CLRTemp = BMPTemp1.GetPixel(intX, intY);

                if (CLRTemp == Color.FromArgb(21, 65, 177))
                {
                    BMPTemp1.SetPixel(intX, intY, Color.Black);
                    intCount++;
                }
            }

            this.PICImage1.Image = BMPTemp1;
            this.PICImage1.Invalidate();
            this.LBLTest.Text = intCount.ToString();
            this.LBLTest.Invalidate();

            if (intCount >= BMPTemp1.Height * BMPTemp1.Width)
            {
                TMRImage1.Enabled = false;
                intCount = 0;
                this.PICImage1.Visible = false;
                this.LBLTest.Visible = false;
            }
        }


        private void TMRImage2_Tick(object sender, EventArgs e)
        {
            Random rndNum = new Random();
            int intNum = 0;
            Color clrTemp;

            bool ImagesMatch()
            {
                /*
                  Compares bmptemp1 with 2

                */
                int intX = 0;
                int intY = 0;
                bool blnCont = true;
                bool blnAllMatch = true;

                while (blnCont)
                {
                    if (BMPTemp1.GetPixel(intX, intY) != BMPTemp2.GetPixel(intX, intY))
                    {
                        blnCont = false;
                        blnAllMatch = false;
                    }

                    intX++;

                    if (intX >= BMPTemp1.Width)
                    {
                        intX = 0;
                        intY++;

                        if (intY >= BMPTemp1.Height)
                        {
                            blnCont = false;
                        }
                    }
                }

                return blnAllMatch;
            }




            for (intNum = 0; intNum < 10000; intNum++)
            {
                intX = Math.Abs(rndNum.Next(this.PICImage1.Width));
                intY = Math.Abs(rndNum.Next(this.PICImage1.Height));

                //get pixel colour from second image
                CLRTemp = BMPTemp2.GetPixel(intX, intY);
                BMPTemp1.SetPixel(intX, intY, CLRTemp);
                intCount++;
            }

            this.PICImage1.Image = BMPTemp1;
            this.PICImage1.Invalidate();

            if (ImagesMatch())
            {
                intCount = 0;
                TMRImage2.Enabled = false;
                this.PICImage1.Visible = false;
            }
        }


        private void TMRPlayAgain_Tick(object sender, EventArgs e)
        {

        }
        private void TMRGameOver_Tick(object sender, EventArgs e)
        {

        }
        private void TMRYouWin_Tick(object sender, EventArgs e)
        {

        }
        private void TMRYouLose_Tick(object sender, EventArgs e)
        {
            intYouLoseAni++;

            switch (intYouLoseAni)
            {
                case 1:
                    GRATemp.DrawRectangle(PENColour1, RECTemp);
                    PICYouLose.ImageLocation = @"C:\RogInvaders\Images\Other\YouLose_1.png";
                    break;
                case 2:
                    GRATemp.DrawRectangle(PENColour2, RECTemp);
                    PICYouLose.ImageLocation = @"C:\RogInvaders\Images\Other\YouLose_2.png";
                    break;
                case 3:
                    GRATemp.DrawRectangle(PENColour3, RECTemp);
                    PICYouLose.ImageLocation = @"C:\RogInvaders\Images\Other\YouLose_3.png";
                    break;
                case 4:
                    GRATemp.DrawRectangle(PENColour4, RECTemp);
                    PICYouLose.ImageLocation = @"C:\RogInvaders\Images\Other\YouLose_4.png";
                    break;
            }

            PICYouLose.Load();

            if (!PICYouLose.Visible)
            {
                PICYouLose.Visible = true;
            }

            if (intYouLoseAni > 3)
            {
                intYouLoseAni = 0;
                TMRYouLose.Enabled = false;
                PICYouLose.Visible = false;
                //erase drawn box
                this.Refresh();
            }

        }

        private void TMRTest_Tick(object sender, EventArgs e)
        {
            Bitmap BMPTemp1 = new Bitmap(this.PICYouLose.Image);
            Bitmap BMPTemp2 = new Bitmap(BMPTemp1.Width, BMPTemp1.Height);
            Color CLRTemp = Color.Transparent;

            int intNum = 0;
            int intNum2 = 0;
            int intNum3 = 0;

            for (intNum3 = 0; intNum3 != BMPTemp1.Height - 1; intNum3++)
            {
                intNum2 = 0;

                for (intNum = 0; intNum != BMPTemp1.Width - 1; intNum++)
                {
                    //get pixel colour
                    CLRTemp = BMPTemp1.GetPixel(intNum, intNum3);
                    //change nose colour
                    if (intCount == 0)
                    {
                      /*
                        1:
                         r: 40
                         g: 70
                         b: 183
                      */
                        if (CLRTemp.R == 40 && CLRTemp.G == 70 && CLRTemp.B == 183)
                        {
                            BMPTemp2.SetPixel(intNum, intNum3, Color.FromArgb(86, 108, 188));
                        }
                        else
                        { //if already white change back
                            if (CLRTemp.R == 255 && CLRTemp.B == 255 && CLRTemp.G == 255)
                            {
                                BMPTemp2.SetPixel(intNum, intNum3, Color.FromArgb(40, 70, 183));
                            }
                            else
                            {
                                BMPTemp2.SetPixel(intNum, intNum3, CLRTemp);
                            }
                        }
                    }
                    if (intCount == 1)
                    {
                        /*
                         r: 86
                         g: 108
                         b: 188
                        */
                        if (CLRTemp.R == 86 && CLRTemp.G == 108 && CLRTemp.B == 188)
                        {
                            BMPTemp2.SetPixel(intNum, intNum3, Color.FromArgb(40, 70, 183));

                        }
                        else
                        { //if already white change back
                            if (CLRTemp.R == 255 && CLRTemp.B == 255 && CLRTemp.G == 255)
                            {
                                BMPTemp2.SetPixel(intNum, intNum3, Color.FromArgb(86, 108, 188));
                            }
                            else
                            {
                                BMPTemp2.SetPixel(intNum, intNum3, CLRTemp);
                            }
                        }
                    }
                    if (intCount == 2)
                    {
                        /*
                         3:
                         r: 130
                         g: 148
                         b: 214
                        */
                        if (CLRTemp.R == 130 && CLRTemp.G == 148 && CLRTemp.B == 214)
                        {
                            BMPTemp2.SetPixel(intNum, intNum3, Color.FromArgb(86, 108, 188));
                        }
                        else
                        { //if already white change back
                            if (CLRTemp.R == 255 && CLRTemp.B == 255 && CLRTemp.G == 255)
                            {
                                BMPTemp2.SetPixel(intNum, intNum3, Color.FromArgb(130, 148, 214));
                            }
                            else
                            {
                                BMPTemp2.SetPixel(intNum, intNum3, CLRTemp);
                            }
                        }
                    }
                    if (intCount == 3)
                    {
                        /*
                         4:
                         r: 188
                         g: 197
                         b: 232
                        */

                        if (CLRTemp.R !=0)
                                {
                            intCount = intCount;
                        }

                        if (CLRTemp.R == 130 && CLRTemp.G == 148 && CLRTemp.B == 214)
                        {
                            BMPTemp2.SetPixel(intNum, intNum3, Color.Green);
                        }
                        else
                        { //if already white change back
                            if (CLRTemp.R == 255 && CLRTemp.B == 255 && CLRTemp.G == 255)
                            {
                                BMPTemp2.SetPixel(intNum, intNum3, Color.FromArgb(188, 197, 232));
                            }
                            else
                            {
                                BMPTemp2.SetPixel(intNum, intNum3, CLRTemp);
                            }
                        }
                    }

                    intNum2++;
                }
            }

            this.PICYouLose.Image = BMPTemp2;
            intCount++;

            if (intCount == 4)
            { 
                intRepeat++;
                intCount = 0;
            }

            if (intRepeat ==4)
            {
                TMRTest.Enabled = false;
                this.PICYouLose.Visible = false;
            }
        }

        //***********form events*******

        private void Form1_Load(object sender, EventArgs e)
        {
            //init timer
            TMRYouLose.Tick += TMRYouLose_Tick;
            TMRGameOver.Tick += TMRGameOver_Tick;
            TMRPlayAgain.Tick += TMRPlayAgain_Tick;
            TMRYouWin.Tick += TMRYouWin_Tick;

            TMRImage1.Tick += TMRImage1_Tick;
            TMRImage2.Tick += TMRImage2_Tick;
            TMRTest.Tick += TMRTest_Tick;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Bitmap BMPTemp1 = new Bitmap(this.PICAlienInvader_1.Image);
            Bitmap BMPTemp2 = new Bitmap(this.PICAlienInvader_1.Width, this.PICAlienInvader_1.Height);
            Color CLRTemp = Color.Transparent;

            int intNum = 0;
            int intNum2 = 0;
            int intNum3 = 0;

            //reverse pixels?
            for (intNum3 = 0; intNum3 != BMPTemp1.Height - 1; intNum3++)
            {
                intNum2 = 0;

                for (intNum = BMPTemp1.Width - 1; intNum != 0; intNum--)
                {
                    //get pixel colour
                    CLRTemp = BMPTemp1.GetPixel(intNum, intNum3);

                    BMPTemp2.SetPixel(intNum2, intNum3, CLRTemp);
                    intNum2++;
                }
            }


            this.PICImage1.Image = BMPTemp2;

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A)
            {
                this.PICPlayer.Left -= 10;
            }
            if (e.KeyCode == Keys.D)
            {
                this.PICPlayer.Left += 10;
            }

        }

        private void TMRAnimatePlayer_Tick(object sender, EventArgs e)
        {
            Bitmap BMPTemp1 = new Bitmap(this.PICPlayer.Image);
            Bitmap BMPTemp2 = new Bitmap(this.PICPlayer.Width, this.PICPlayer.Height);
            Color CLRTemp = Color.Transparent;

            int intNum = 0;
            int intNum2 = 0;
            int intNum3 = 0;

            for (intNum3 = 0; intNum3 != BMPTemp1.Height - 1; intNum3++)
            {
                intNum2 = 0;

                for (intNum = 0; intNum != BMPTemp1.Width - 1; intNum++)
                {
                    //get pixel colour
                    CLRTemp = BMPTemp1.GetPixel(intNum, intNum3);

                    //change nose colour
                    if (CLRTemp.R == 122 && CLRTemp.B == 122 && CLRTemp.G == 122)
                    {
                        BMPTemp2.SetPixel(intNum, intNum3, Color.White);
                    }
                    else
                    { //if already white change back
                        if (CLRTemp.R == 255 && CLRTemp.B == 255 && CLRTemp.G == 255)
                        {
                            BMPTemp2.SetPixel(intNum, intNum3, Color.FromArgb(122,122,122));
                        }
                        else
                        {
                            BMPTemp2.SetPixel(intNum, intNum3, CLRTemp);
                        }
                    }

                    intNum2++;
                }
            }

            this.PICPlayer.Image = BMPTemp2;

        }

        private void button6_Click(object sender, EventArgs e)
        {
            TMRAnimatePlayer.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //define rectangle to "house" image
            GRATemp = this.CreateGraphics();
            RECTemp = new Rectangle(10, 120, 800, 280);
            TMRYouLose.Interval = 4000;
            TMRYouLose.Enabled = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.PICYouLose.Visible = true;
            TMRTest.Interval = 1000;
            TMRTest.Enabled = true;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.LBLTest.Visible = true;
            this.PICImage1.ImageLocation = @"C:\RogInvaders\Images\Other\Image1.png";
            this.PICImage1.Load();
            this.PICImage1.Visible = true;
            BMPTemp1 = new Bitmap(this.PICImage1.Image);
            TMRImage1.Interval = 100;
            TMRImage1.Enabled = true;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.PICImage1.ImageLocation = @"C:\RogInvaders\Images\Other\Image1.png";
            this.PICImage1.Load();
            this.PICImage1.Visible = true;
            BMPTemp1 = new Bitmap(this.PICImage1.Image);
            BMPTemp2 = new Bitmap(this.PICImage2.Image);
            TMRImage2.Interval = 100;
            TMRImage2.Enabled = true;
        }
    }
}
