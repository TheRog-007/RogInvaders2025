using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GraphicsTest
{
    public partial class frmMain : Form
    {
        //left
        int intAlienMothership_Left = 180;
        //top
        int intAlienMothership_Top = -100;

        int intBeamAni = 1;
        int intBeamAniTimes = 1;
        int intInvadersAni = 1;
        Timer TMRAnimateInvaders = null;
        Timer TMRMoveInvaders = null;


        public frmMain()
        {
            InitializeComponent();
        }

        private void TMRMoveInvaders_Tick(object sender, EventArgs e)
        {
            //move aliens to left to players ship

            //if last alien invader moved stop beam
            if (this.PICAlienInvader_4.Left != this.PICBeam.Left)
            {           
                this.TMRBeam.Enabled = false;
                this.PICBeam.Visible = false;
            }

            //move aliens
            if (this.PICAlienInvader_1.Left <= this.PICPlayer.Left + this.PICPlayer.Width + 20)
            {
                //first alien invader reached player
                TMRMoveInvaders.Enabled = false;
                //clsActivePlayer.Explode();
            }
            else
            {
                this.PICAlienInvader_1.Left = this.PICAlienInvader_1.Left - (this.PICAlienInvader_1.Width + 12);

                if (this.PICAlienInvader_1.Left < this.PICAlienInvader_2.Left - (this.PICAlienInvader_1.Width + 24))
                {
                    this.PICAlienInvader_2.Left = this.PICAlienInvader_2.Left - (this.PICAlienInvader_1.Width + 12);
                }

                if (this.PICAlienInvader_2.Left < this.PICAlienInvader_3.Left - (this.PICAlienInvader_1.Width + 24))
                {
                    this.PICAlienInvader_3.Left = this.PICAlienInvader_3.Left - (this.PICAlienInvader_1.Width + 12);
                }

                if (this.PICAlienInvader_3.Left < this.PICAlienInvader_4.Left - (this.PICAlienInvader_1.Width + 24))
                {
                    this.PICAlienInvader_4.Left = this.PICAlienInvader_4.Left - (this.PICAlienInvader_1.Width + 12);
                }
            }
        }

        private void TMRAnimateInvaders_Tick(object sender, EventArgs e)
        {
        /*
            
            4 invaders each starts with a different animation
          
         */
            switch (intInvadersAni)
            {
                case 1:
                    this.PICAlienInvader_1.ImageLocation = "C:\\RogInvaders\\Images\\Aliens\\AlienInvader_1.png";
                    this.PICAlienInvader_2.ImageLocation = "C:\\RogInvaders\\Images\\Aliens\\AlienInvader_2.png";
                    this.PICAlienInvader_3.ImageLocation = "C:\\RogInvaders\\Images\\Aliens\\AlienInvader_3.png";
                    break;
                case 2:
                    this.PICAlienInvader_1.ImageLocation = "C:\\RogInvaders\\Images\\Aliens\\AlienInvader_2.png";
                    this.PICAlienInvader_2.ImageLocation = "C:\\RogInvaders\\Images\\Aliens\\AlienInvader_3.png";
                    this.PICAlienInvader_3.ImageLocation = "C:\\RogInvaders\\Images\\Aliens\\AlienInvader_1.png";
                    this.PICAlienInvader_4.ImageLocation = "C:\\RogInvaders\\Images\\Aliens\\AlienInvader_2.png";
                    break;
                case 3:
                    this.PICAlienInvader_1.ImageLocation = "C:\\RogInvaders\\Images\\Aliens\\AlienInvader_3.png";
                    this.PICAlienInvader_2.ImageLocation = "C:\\RogInvaders\\Images\\Aliens\\AlienInvader_1.png";
                    this.PICAlienInvader_3.ImageLocation = "C:\\RogInvaders\\Images\\Aliens\\AlienInvader_2.png";
                    this.PICAlienInvader_4.ImageLocation = "C:\\RogInvaders\\Images\\Aliens\\AlienInvader_3.png";
                    break;
            }

            intInvadersAni++;

            if (intInvadersAni > 3)
            {
                intInvadersAni = 1;
            }
        }

        //------------------form events---
        private void Init()
        {
            //set alien wave pos off screen top
            this.PICAlienMothership.Top = intAlienMothership_Top;
            //set left pos
            this.PICAlienMothership.Left = intAlienMothership_Left;
        }

        private void TMRInvade_Tick(object sender, EventArgs e)
        {
            //move wave down
            if (this.PICAlienMothership.Top + this.PICAlienMothership.Height < this.Height - 120)
            {
                if (this.PICAlienMothership.Top < 300 && this.PICAlienMothership.Left == intAlienMothership_Left)
                {
                    this.PICAlienMothership.Top += 20;
                }
                else
                {
                    //aliens reached right hand edge?
                    if (this.PICAlienMothership.Left + this.PICAlienMothership.Width < 1000)
                    {
                        //if moved to 500 pixels from top move right to edge of screen
                        this.PICAlienMothership.Left += 20;
                    }
                    else
                    {
                        //move into "beam" position
                        if (this.PICAlienMothership.Top + this.PICAlienMothership.Height < this.Height - 120)
                        {
                            this.PICAlienMothership.Top += 20;
                        }
                    }
                }
            }
            
            //draw beam
            if (this.PICAlienMothership.Top + this.PICAlienMothership.Height >= this.Height - 140)
            {
                this.TMRInvade.Enabled = false;
                this.PICAlienMothership.Top = this.PICPlayer.Top -60;

                this.TMRBeam.Enabled = true;
                this.PICBeam.Left = this.PICAlienMothership.Left + 44;
                this.PICBeam.Top = this.PICAlienMothership.Top + this.PICAlienMothership.Height;
                this.PICBeam.Visible = true;

                TMRAnimateInvaders = new Timer();
                TMRAnimateInvaders.Tick += TMRAnimateInvaders_Tick;
                TMRAnimateInvaders.Interval = 800;
                TMRAnimateInvaders.Enabled = true;

                TMRMoveInvaders = new Timer();
                TMRMoveInvaders.Tick += TMRMoveInvaders_Tick;
                TMRMoveInvaders.Interval = 800;
                TMRMoveInvaders.Enabled = true;

                this.PICBeam.SendToBack();
                //position invaders together under beam
                this.PICAlienInvader_1.Left = this.PICBeam.Left;
                this.PICAlienInvader_2.Left = this.PICBeam.Left;
                this.PICAlienInvader_3.Left = this.PICBeam.Left;
                this.PICAlienInvader_4.Left = this.PICBeam.Left;
                //show invaders
                this.PICAlienInvader_1.Visible = true;
                this.PICAlienInvader_2.Visible = true;
                this.PICAlienInvader_3.Visible = true;
                this.PICAlienInvader_4.Visible = true;
            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            Init();
        }
        private void TMRBeam_Tick(object sender, EventArgs e)
        {
            switch (intBeamAni)
            {
                case 1:
                    this.PICBeam.ImageLocation = "C:\\RogInvaders\\Images\\Aliens\\beam1.png";
                    break;
                case 2:
                    this.PICBeam.ImageLocation = "C:\\RogInvaders\\Images\\Aliens\\beam2.png";
                    break;
                case 3:
                    this.PICBeam.ImageLocation = "C:\\RogInvaders\\Images\\Aliens\\beam3.png";
                    break;
                case 4:
                    this.PICBeam.ImageLocation = "C:\\RogInvaders\\Images\\Aliens\\beam4.png";
                    break;
            }

            intBeamAni++;

            if (intBeamAni > 4)
            {
                intBeamAni = 1;
                intBeamAniTimes++;
            }
        }
    }
}
