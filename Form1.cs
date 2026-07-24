using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Long_Game
{
    public class hero
    {
        public int x, y;
        public List<Bitmap> idelr = new List<Bitmap>();
        public List<Bitmap> idell = new List<Bitmap>();
        public List<Bitmap> runr = new List<Bitmap>();
        public List<Bitmap> runl = new List<Bitmap>();
        public List<Bitmap> jumpr = new List<Bitmap>();
        public List<Bitmap> jumpl = new List<Bitmap>();
        public List<Bitmap> jumpdr = new List<Bitmap>();
        public List<Bitmap> jumpdl = new List<Bitmap>();
        public List<Bitmap> shootr = new List<Bitmap>();
        public List<Bitmap> shootl = new List<Bitmap>();
        public List<Bitmap> down = new List<Bitmap>();
        public int currentidelr = 0;
        public int currentidell = 0;
        public int currentrunr = 0;
        public int currentrunl = 0;
        public int currentjumpr = 0;
        public int currentjumpl = 0;
        public int currentjumpdr = 0;
        public int currentjumpdl = 0;
        public int currentdown = 0;

    }
    public class background
    {
        public Rectangle rcDst, rcSrc;
        public Bitmap img;
    }
    public class bulithr
    {
        public int x, y;
        public Bitmap img;
        public List<Bitmap> lbulithr = new List<Bitmap>();
        public int currentbulitr = 0;
    }
    public class bulithl
    {
        public int x, y;
        public Bitmap img;
        public List<Bitmap> lbulithl = new List<Bitmap>();
        public int currentbulitl = 0;
    }

    public class ladder
    {
        public Rectangle rcDst, rcSrc;
        public Bitmap img;
    }

    public class leserhl
    {
        public int x, y;
        public Bitmap img;
        public List<Bitmap> lleserhl = new List<Bitmap>();
        public int currentleserl = 0;
    }
    public class leserhr
    {
        public int x, y;
        public Bitmap img;
        public List<Bitmap> lleserhr = new List<Bitmap>();
        public int currentleserr = 0;
    }
    public class elevator
    {
        public int x, y;
        public Bitmap img;
    }

    public class land
    {
        public Rectangle rcDst, rcSrc;
        public Bitmap img;
    }
    public class enemy1
    {
        public int x, y;
        public Bitmap img;
        public List<Bitmap> lenemy1 = new List<Bitmap>();
        public int currentenemy1 = 0;
    }
    public class explode
    {
        public int x, y;
        public Bitmap img;
    }

    public class bulitee
    {
        public int x, y;
        public Bitmap img;
    }

    public class enemy2
    {
        public int x, y;
        public Bitmap img;
        public List<Bitmap> lshoot = new List<Bitmap>();
        public int currentenemy2 = 0;
    }

    public class life
    {
        public int x, y;
        public Bitmap img;
    }
    public partial class Form1 : Form
    {
        Bitmap off;
        Timer tt = new Timer();
        int ctTick = 0;
        int ctTick2 = 0;
        int ctTick3 = 0;
        int ctTick4 = 0;
        int fidelr = 1;
        int fidell = 0;
        int frunr = 0;
        int frunl = 0;
        int fjumpr = 0;
        int fjumpl = 0;
        int fjumpdr = 0;
        int fjumpdl = 0;
        int ctjump = 0;
        int fshootr = 0;
        int fshootl = 0;
        int fleserr = 0;
        int fleserl = 0;
        int felevator = 1;
        int felevatoru = 1;
        int felevatord = 0;
        int felevetorwithhero = 0;
        int flandwithhero = 0;
        int ctladder = 0;
        int fdown = 0;
        int fup = 0;
        int freach = 0;
        int cthit = 0;
        int fwin = 0;
        int flose = 0;
        int score = 0;
        List<hero> lheros = new List<hero>();
        List<background> lback = new List<background>();
        List<ladder> lladder = new List<ladder>();
        List<bulithr> lbulitshr = new List<bulithr>();
        List<bulithl> lbulitshl = new List<bulithl>();
        List<bulitee> lbulitee = new List<bulitee>();
        List<leserhl> lleserhl = new List<leserhl>();
        List<leserhr> lleserhr = new List<leserhr>();
        List<elevator> lelevator = new List<elevator>();
        List<land> lland = new List<land>();
        List<enemy1> lenemy1 = new List<enemy1>();
        List<enemy2> lenemy2 = new List<enemy2>();
        List<explode> lexplode = new List<explode>();
        List<life> llife = new List<life>();
        public Form1()
        {
            this.WindowState = FormWindowState.Maximized;
            this.Load += Form1_Load1;
            this.Paint += Form1_Paint;
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;
            tt.Tick += Tt_Tick;
            tt.Interval = 120;
            tt.Start();
        }



        private void Tt_Tick(object sender, EventArgs e)
        {
            if (fwin == 0 && flose == 0)
            {
                if (ctTick % 2 == 0)
                {
                    score += 1;
                }
                idelh();
                if (fjumpl == 1)
                {
                    jump();
                }
                if (fjumpr == 1)
                {
                    jump();
                }
                if (fjumpdl == 1)
                {
                    doublejump();
                }
                if (fjumpdr == 1)
                {
                    doublejump();
                }
                if (fleserr == 1)
                {
                    ctTick2++;
                }
                if (ctTick2 >= 10 && fleserr == 1)
                {
                    ctTick2 = 0;
                    fleserr = 0;
                    fshootr = 0;
                    fidelr = 1;
                }
                if (ctTick3 >= 10 && fleserl == 1)
                {
                    ctTick3 = 0;
                    fleserl = 0;
                    fshootl = 0;
                    fidell = 1;
                }
                if (fleserl == 1)
                {
                    ctTick3++;
                }
                if (felevator == 1)
                {
                    moveelevator();
                }
                if (ctTick4 >= 4)
                {
                    lexplode.RemoveAt(0);
                    ctTick4 = 0;
                }
                if (lexplode.Count > 0)
                {
                    ctTick4++;
                }
                if (lenemy1.Count != 0)
                {
                    if (lenemy1[0].currentenemy1 == 1 && ctTick == 10)
                    {
                        lenemy1[0].currentenemy1 = 0;
                        ctTick = 0;
                    }
                    if (lenemy1[0].currentenemy1 == 0 && ctTick == 10)
                    {
                        lenemy1[0].currentenemy1 = 1;
                        ctTick = 0;
                    }
                }
                for (int k = 0; k < lenemy2.Count; k++)
                {
                    if (lenemy2[0].x <= 1000)
                    {
                        freach = 1;
                    }
                }
                if (freach == 1 && ctTick >= 4)
                {
                    moveenemy2();
                    ctTick = 0;
                }
                isheth();
                movebulitee();
                gravity();
                checkland();
                checkelevator();
                moveleserhr();
                moveleserhl();
                movebulitshl();
                movebulitshr();
                ctTick++;
                ishitl();
                ishitb();
            }
            DrawDubb(this.CreateGraphics());
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                if (lheros[0].x >= lladder[0].rcDst.X - 90 && lheros[0].x <= lladder[0].rcDst.X)
                {
                    fdown = 1;
                    frunl = 0;
                    frunr = 0;
                    fjumpr = 0;
                    fjumpl = 0;
                    fjumpdr = 0;
                    fjumpdl = 0;
                    fidell = 0;
                    fidelr = 0;
                    fshootl = 0;
                    fshootr = 0;
                    lheros[0].currentdown++;
                    if (lheros[0].currentdown >= 1)
                    {
                        lheros[0].currentrunr = 0;
                    }
                    lheros[0].y += 5;
                }
            }
            if (e.KeyCode == Keys.Right)
            {
                frunr = 1;
                fdown = 0;
                fidelr = 0;
                fidell = 0;
                frunl = 0;
                fjumpr = 0;
                fup = 0;
                fjumpl = 0;
                fjumpdr = 0;
                fjumpdl = 0;
                fshootl = 0;
                fshootr = 0;
                lelevator[0].x -= 5;
                lladder[0].rcDst.X -= 5;
                lland[0].rcDst.X -= 5;
                for (int i = 0; i < lbulitee.Count; i++)
                {
                    lbulitee[0].x -= 5;
                }
                for (int i = 0; i < lenemy2.Count; i++)
                {
                    lenemy2[0].x -= 5;
                }
                for (int i = 0; i < lenemy1.Count; i++)
                {
                    lenemy1[0].x -= 5;
                }
                if (ctladder == 1)
                {
                    lladder[1].rcDst.X -= 5;
                }
                lback[0].rcSrc.X += 5;
                if (lback[0].rcSrc.X >= lback[0].img.Width)
                {
                    lback[0].rcSrc.X = 0;
                }
                lheros[0].currentrunr++;
                if (lheros[0].currentrunr == 5)
                {
                    lheros[0].currentrunr = 0;
                }
            }
            if (e.KeyCode == Keys.Left)
            {
                frunl = 1;
                frunr = 0;
                fdown = 0;
                fup = 0;
                fjumpr = 0;
                fjumpl = 0;
                fjumpdr = 0;
                fjumpdl = 0;
                fidell = 0;
                fidelr = 0;
                fshootl = 0;
                fshootr = 0;
                if (lback[0].rcSrc.X > 0)
                {
                    lelevator[0].x += 5;
                    lladder[0].rcDst.X += 5;
                    lland[0].rcDst.X += 5;
                    if (ctladder == 1)
                    {
                        lladder[1].rcDst.X += 5;
                    }
                    for (int i = 0; i < lbulitee.Count; i++)
                    {
                        lbulitee[0].x -= 5;
                    }

                    for (int i = 0; i < lenemy1.Count; i++)
                    {
                        lenemy1[0].x += 5;
                    }
                    for (int i = 0; i < lenemy2.Count; i++)
                    {
                        lenemy2[0].x += 5;
                    }
                    lback[0].rcSrc.X -= 5;
                }
                if (lback[0].rcSrc.X < 0)
                {
                    lback[0].rcSrc.X += 5;
                }
                if (lback[0].rcSrc.X >= lback[0].img.Width)
                {
                    lback[0].rcSrc.X = 0;
                }
                lheros[0].currentrunl++;
                if (lheros[0].currentrunl == 5)
                {
                    lheros[0].currentrunl = 0;
                }
            }
            if (e.KeyCode == Keys.Up)
            {
                ctjump++;
                if (ctjump >= 0)
                {
                    if (fidell == 1)
                    {
                        frunl = 0;
                        frunr = 0;
                        fjumpr = 0;
                        fdown = 0;
                        fup = 0;
                        fjumpl = 1;
                        fjumpdr = 0;
                        fjumpdl = 0;
                        fidell = 0;
                        fidelr = 0;
                        fshootl = 0;
                        fshootr = 0;
                    }
                    if (fidelr == 1)
                    {
                        frunl = 0;
                        frunr = 0;
                        fjumpr = 1;
                        fjumpl = 0;
                        fjumpdr = 0;
                        fjumpdl = 0;
                        fidell = 0;
                        fshootl = 0;
                        fshootr = 0;
                        fidelr = 0;
                    }
                    if (frunl == 1)
                    {
                        frunl = 0;
                        frunr = 0;
                        fjumpr = 0;
                        fjumpl = 1;
                        fjumpdr = 0;
                        fjumpdl = 0;
                        fidell = 0;
                        fidelr = 0;
                        fshootl = 0;
                        fshootr = 0;
                    }
                    if (frunr == 1)
                    {
                        frunl = 0;
                        frunr = 0;
                        fjumpr = 1;
                        fjumpl = 0;
                        fjumpdr = 0;
                        fjumpdl = 0;
                        fidell = 0;
                        fidelr = 0;
                        fshootl = 0;
                        fshootr = 0;
                    }
                }
            }
            if (e.KeyCode == Keys.Space)
            {
                ctjump++;
                if (ctjump >= 0)
                {
                    if (fidell == 1)
                    {
                        frunl = 0;
                        frunr = 0;
                        fjumpr = 0;
                        fdown = 0;
                        fjumpl = 0;
                        fup = 0;
                        fjumpdr = 0;
                        fjumpdl = 1;
                        fidell = 0;
                        fidelr = 0;
                        fshootl = 0;
                        fshootr = 0;
                    }
                    if (fidelr == 1)
                    {
                        frunl = 0;
                        frunr = 0;
                        fjumpr = 0;
                        fjumpl = 0;
                        fjumpdr = 1;
                        fjumpdl = 0;
                        fidell = 0;
                        fidelr = 0;
                        fshootl = 0;
                        fshootr = 0;
                    }
                    if (frunl == 1)
                    {
                        frunl = 0;
                        frunr = 0;
                        fjumpr = 0;
                        fjumpl = 0;
                        fjumpdr = 0;
                        fjumpdl = 1;
                        fidell = 0;
                        fidelr = 0;
                        fshootl = 0;
                        fshootr = 0;
                    }
                    if (frunr == 1)
                    {
                        frunl = 0;
                        frunr = 0;
                        fjumpr = 0;
                        fjumpl = 0;
                        fjumpdr = 1;
                        fjumpdl = 0;
                        fidell = 0;
                        fidelr = 0;
                        fshootl = 0;
                        fshootr = 0;
                    }
                }
            }
            if (e.KeyCode == Keys.Z)
            {
                if (fidell == 1)
                {
                    frunl = 0;
                    frunr = 0;
                    fjumpr = 0;
                    fjumpl = 0;
                    fjumpdr = 0;
                    fup = 0;
                    fdown = 0;
                    fjumpdl = 0;
                    fidell = 0;
                    fidelr = 0;
                    fshootl = 1;
                    fshootr = 0;
                    createbulitehl();
                }
                if (fidelr == 1)
                {
                    frunl = 0;
                    frunr = 0;
                    fjumpr = 0;
                    fjumpl = 0;
                    fjumpdr = 0;
                    fjumpdl = 0;
                    fidell = 0;
                    fidelr = 0;
                    fshootl = 0;
                    fshootr = 1;
                    createbulitehr();
                }
                if (frunl == 1)
                {
                    frunl = 0;
                    frunr = 0;
                    fjumpr = 0;
                    fjumpl = 0;
                    fjumpdr = 0;
                    fjumpdl = 0;
                    fidell = 0;
                    fidelr = 0;
                    fshootl = 1;
                    fshootr = 0;
                    createbulitehl();
                }
                if (frunr == 1)
                {
                    frunl = 0;
                    frunr = 0;
                    fjumpr = 0;
                    fjumpl = 0;
                    fjumpdr = 0;
                    fjumpdl = 0;
                    fidell = 0;
                    fidelr = 0;
                    fshootl = 0;
                    fshootr = 1;
                    createbulitehr();
                }
            }
            if (e.KeyCode == Keys.X)
            {
                if (fidell == 1)
                {
                    frunl = 0;
                    frunr = 0;
                    fjumpr = 0;
                    fjumpl = 0;
                    fup = 0;
                    fdown = 0;
                    fjumpdr = 0;
                    fjumpdl = 0;
                    fidell = 0;
                    fidelr = 0;
                    fshootl = 1;
                    fleserl = 1;
                    fshootr = 0;
                    fleserr = 0;
                    createleserhl();
                }
                if (fidelr == 1)
                {
                    frunl = 0;
                    frunr = 0;
                    fjumpr = 0;
                    fjumpl = 0;
                    fjumpdr = 0;
                    fjumpdl = 0;
                    fidell = 0;
                    fidelr = 0;
                    fshootl = 0;
                    fshootr = 1;
                    fleserr = 1;
                    fleserl = 0;
                    createleserhr();
                }
                if (frunl == 1)
                {
                    frunl = 0;
                    frunr = 0;
                    fjumpr = 0;
                    fjumpl = 0;
                    fjumpdr = 0;
                    fjumpdl = 0;
                    fidell = 0;
                    fidelr = 0;
                    fshootl = 1;
                    fshootr = 0;
                    fleserr = 0;
                    fleserl = 1;
                    createleserhl();
                }
                if (frunr == 1)
                {
                    frunl = 0;
                    frunr = 0;
                    fjumpr = 0;
                    fjumpl = 0;
                    fjumpdr = 0;
                    fjumpdl = 0;
                    fidell = 0;
                    fidelr = 0;
                    fshootl = 0;
                    fshootr = 1;
                    fleserr = 1;
                    fleserl = 0;
                    createleserhr();
                }
            }
            if (e.KeyCode == Keys.M)
            {
                if (lheros[0].x >= lladder[0].rcDst.X - 90 && lheros[0].x <= lladder[0].rcDst.X)
                {
                    fdown = 0;
                    fup = 1;
                    frunl = 0;
                    frunr = 0;
                    fjumpr = 0;
                    fjumpl = 0;
                    fjumpdr = 0;
                    fjumpdl = 0;
                    fidell = 0;
                    fidelr = 0;
                    fshootl = 0;
                    fshootr = 0;
                    lheros[0].currentdown++;
                    if (lheros[0].currentdown >= 1)
                    {
                        lheros[0].currentrunr = 0;
                    }
                    lheros[0].y -= 5;
                }
            }

        }
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                if (frunl == 1)
                {
                    frunr = 0;
                    frunl = 0;
                    fidelr = 0;
                    fidell = 1;
                }
            }
            if (e.KeyCode == Keys.Right)
            {
                if (frunr == 1)
                {
                    frunr = 0;
                    frunl = 0;
                    fidell = 0;
                    fidelr = 1;
                }
            }
            if (e.KeyCode == Keys.Z)
            {
                if (fshootl == 1)
                {
                    frunr = 0;
                    frunl = 0;
                    fidell = 1;
                    fshootr = 0;
                    fshootl = 0;
                    fidelr = 0;
                    fleserr = 0;
                    fleserl = 0;
                }
                if (fshootr == 1)
                {
                    frunr = 0;
                    frunl = 0;
                    fidelr = 1;
                    fshootr = 0;
                    fshootl = 0;
                    fidell = 0;
                    fleserr = 0;
                    fleserl = 0;
                }
            }
            lheros[0].currentidelr = 0;
            lheros[0].currentidell = 0;
            lheros[0].currentrunr = 0;
            lheros[0].currentrunl = 0;
        }
        /////////////////////////////////////////////////////////////////////////////////////////////////////////
        void idelh()
        {
            if (fidelr == 1)
            {
                lheros[0].currentidelr++;
                if (lheros[0].currentidelr == 5)
                {
                    lheros[0].currentidelr = 0;
                }
            }
            if (fidell == 1)
            {
                lheros[0].currentidell++;
                if (lheros[0].currentidell == 5)
                {
                    lheros[0].currentidell = 0;
                }
            }
        }
        void jump()
        {
            if (fjumpr == 1)
            {
                if (lheros[0].currentjumpr != 9)
                {
                    lheros[0].currentjumpr++;
                }
                if (lheros[0].currentjumpr < 4)
                {
                    lheros[0].y -= 30;
                }
                lelevator[0].x -= 15;
                lladder[0].rcDst.X -= 15;
                lland[0].rcDst.X -= 15;
                for (int i = 0; i < lbulitee.Count; i++)
                {
                    lbulitee[0].x -= 15;
                }
                for (int i = 0; i < lenemy1.Count; i++)
                {
                    lenemy1[0].x -= 15;
                }
                for (int i = 0; i < lenemy2.Count; i++)
                {
                    lenemy2[0].x -= 15;
                }
                if (ctladder == 1)
                {
                    lladder[1].rcDst.X -= 15;
                }
                lback[0].rcSrc.X += 15;
                if (lheros[0].y >= this.ClientSize.Height - 140)
                {
                    frunl = 0;
                    frunr = 0;
                    fjumpr = 0;
                    fjumpl = 0;
                    fjumpdr = 0;
                    fjumpdl = 0;
                    fidell = 0;
                    fidelr = 1;
                    lheros[0].y = this.ClientSize.Height - 140;
                    ctjump = 0;
                    lheros[0].currentjumpr = 0;
                }
            }
            if (fjumpl == 1)
            {
                if (lheros[0].currentjumpl != 8)
                {
                    lheros[0].currentjumpl++;
                }
                if (lheros[0].currentjumpl < 4)
                {
                    lheros[0].y -= 30;
                }
                for (int i = 0; i < lbulitee.Count; i++)
                {
                    lbulitee[0].x += 15;
                }
                lelevator[0].x += 15;
                lladder[0].rcDst.X += 15;
                lland[0].rcDst.X += 15;
                for (int i = 0; i < lenemy1.Count; i++)
                {
                    lenemy1[0].x += 15;
                }
                for (int i = 0; i < lenemy2.Count; i++)
                {
                    lenemy2[0].x += 15;
                }
                if (ctladder == 1)
                {
                    lladder[1].rcDst.X += 15;
                }
                lback[0].rcSrc.X -= 15;
                if (lheros[0].y >= this.ClientSize.Height - 140)
                {
                    frunl = 0;
                    frunr = 0;
                    fjumpr = 0;
                    fjumpl = 0;
                    fjumpdr = 0;
                    fjumpdl = 0;
                    fidell = 1;
                    fidelr = 0;
                    lheros[0].y = this.ClientSize.Height - 140;
                    ctjump = 0;
                    lheros[0].currentjumpl = 0;
                }
            }
        }  
        void doublejump()
        {
            if (fjumpdr == 1)
            {
                if (lheros[0].currentjumpdr != 11)
                {
                    lheros[0].currentjumpdr++;
                }
                if (lheros[0].currentjumpdr < 6)
                {
                    lheros[0].y -= 40;
                }
                lelevator[0].x -= 25;
                lladder[0].rcDst.X -= 25;
                if (ctladder == 1)
                {
                    lladder[1].rcDst.X -= 25;
                }
                lland[0].rcDst.X -= 25;
                for (int i = 0; i < lenemy1.Count; i++)
                {
                    lenemy1[0].x -= 25;
                }
                for (int i = 0; i < lbulitee.Count; i++)
                {
                    lbulitee[0].x -= 25;
                }

                for (int i = 0; i < lenemy2.Count; i++)
                {
                    lenemy2[0].x -= 25;
                }
                lback[0].rcSrc.X += 25;
                if (lheros[0].y >= this.ClientSize.Height - 140)
                {
                    frunl = 0;
                    frunr = 0;
                    fjumpr = 0;
                    fjumpl = 0;
                    fjumpdr = 0;
                    fjumpdl = 0;
                    fidell = 0;
                    fidelr = 1;
                    lheros[0].y = this.ClientSize.Height - 140;
                    ctjump = 0;
                    lheros[0].currentjumpdr = 0;
                }
            }
            if (fjumpdl == 1)
            {
                if (lheros[0].currentjumpdl != 11)
                {
                    lheros[0].currentjumpdl++;
                }
                if (lheros[0].currentjumpdl < 6)
                {
                    lheros[0].y -= 40;
                }
                lelevator[0].x += 25;
                lladder[0].rcDst.X += 25;
                for (int i = 0; i < lbulitee.Count; i++)
                {
                    lbulitee[0].x += 25;
                }
                if (ctladder == 1)
                {
                    lladder[1].rcDst.X += 25;
                }
                lland[0].rcDst.X += 25;
                for (int i = 0; i < lenemy1.Count; i++)
                {
                    lenemy1[0].x += 25;
                }
                for (int i = 0; i < lenemy2.Count; i++)
                {
                    lenemy2[0].x += 25;
                }
                lback[0].rcSrc.X -= 25;
                if (lheros[0].y >= this.ClientSize.Height - 140)
                {
                    frunl = 0;
                    frunr = 0;
                    fjumpr = 0;
                    fjumpl = 0;
                    fjumpdr = 0;
                    fjumpdl = 0;
                    fidell = 1;
                    fidelr = 0;
                    lheros[0].y = this.ClientSize.Height - 140;
                    ctjump = 0;
                    lheros[0].currentjumpdl = 0;
                }
            }
        }
        void movebulitshr()
        {
            for (int i = 0; i < lbulitshr.Count; i++)
            {
                if (lbulitshr[i].currentbulitr != 3) // frame 3
                {
                    lbulitshr[i].currentbulitr++;
                }
                lbulitshr[i].x += 25;
            }
            for (int i = 0; i < lbulitshr.Count; i++)
            {
                if (lbulitshr[i].x >= this.ClientSize.Width)
                {
                    lbulitshr.RemoveAt(i);
                    i--;
                }
            }
        }
        void movebulitshl()
        {
            for (int i = 0; i < lbulitshl.Count; i++)
            {
                if (lbulitshl[i].currentbulitl != 3)
                {
                    lbulitshl[i].currentbulitl++;
                }
                lbulitshl[i].x -= 25;
            }
            for (int i = 0; i < lbulitshl.Count; i++)
            {
                if (lbulitshl[i].x <= 0)
                {
                    lbulitshl.RemoveAt(i);
                    i--;
                }
            }
        }
        void moveleserhr()
        {
            for (int i = 0; i < lleserhr.Count; i++)
            {
                if (fleserr == 1)
                {
                    if (lleserhr[i].currentleserr < 6) // byb3d lasser 3n hero
                    {
                        lleserhr[i].currentleserr++;
                    }
                }
                if (fleserr == 0)
                {
                    if (lleserhr[i].currentleserr < 11)
                    {
                        lleserhr[i].currentleserr++;
                        lleserhr[i].x += 50;
                    }
                    else
                    {
                        lleserhr.RemoveAt(i);
                        i--;
                    }
                }
            }
        }
        void moveleserhl()
        {
            for (int i = 0; i < lleserhl.Count; i++)
            {
                if (fleserl == 1)
                {
                    if (lleserhl[i].currentleserl != 6)
                    {
                        lleserhl[i].currentleserl++;
                        if (lleserhl[i].currentleserl != 0)
                        {
                            lleserhl[i].x -= 50;
                        }
                    }
                }
                if (fleserl == 0)
                {
                    if (lleserhl[i].currentleserl < 11)
                    {
                        lleserhl[i].currentleserl++;
                        lleserhl[i].x += (lleserhl[i].lleserhl[lleserhl[i].currentleserl].Width - lleserhl[i].lleserhl[lleserhl[i].currentleserl + 1].Width);
                    }
                    else
                    {
                        lleserhl.RemoveAt(i);
                        i--;
                    }
                }
            }
        }
        void moveelevator()
        {
            if (felevatoru == 1)
            {
                if (felevetorwithhero == 1 && flandwithhero == 0)
                {
                    lheros[0].y -= 5;
                }
                lelevator[0].y -= 5;
                if (lelevator[0].y <= (this.ClientSize.Height - 140) - 210)
                {
                    felevatord = 1;
                    felevatoru = 0;
                }
            }
            if (felevatoru == 0)
            {
                if (felevetorwithhero == 1 && flandwithhero == 0)
                {
                    lheros[0].y += 5;
                }
                lelevator[0].y += 5;
                if (lelevator[0].y >= this.ClientSize.Height - 75)
                {
                    felevatord = 0;
                    felevatoru = 1;
                }
            }
        }
        void checkland()
        {
            if (lheros[0].x >= lland[0].rcDst.X - 30 && lheros[0].x <= lland[0].rcDst.X + 640)
            {
                if ((this.ClientSize.Height - 140) - 150 >= lheros[0].y + lheros[0].runr[0].Height)
                {
                    flandwithhero = 1;
                    felevetorwithhero = 0;

                }
            }
            else
            {
                flandwithhero = 0;
            }
        }
        void checkelevator()
        {
            if (lheros[0].x >= lelevator[0].x - 15 && lheros[0].x <= lelevator[0].x + lelevator[0].img.Width - 15)
            {
                if (lelevator[0].y >= lheros[0].y + lheros[0].idelr[0].Height)
                {
                    felevetorwithhero = 1;
                }
            }
            else
            {
                felevetorwithhero = 0;
            }
        }
        void movebulitee()
        {
            for (int i = 0; i < lbulitee.Count; i++)
            {
                lbulitee[i].x -= 25;
            }
            for (int i = 0; i < lbulitee.Count; i++)
            {
                if (lbulitee[i].x < 0)
                {
                    lbulitee.RemoveAt(i);
                    i--;
                }
            }
        }
        void moveenemy2()
        {
            if (lenemy2[0].currentenemy2 < 6)
            {
                lenemy2[0].currentenemy2++;
                if (lenemy2[0].currentenemy2 == 3)
                {
                    createbulitee();
                }
                if (lenemy2[0].currentenemy2 >= 6)
                {
                    lenemy2[0].currentenemy2 = 0;
                }
            }
            else
            {
                lenemy2[0].currentenemy2 = 0;
            }
        }
        void gravity()
        {
            if (felevetorwithhero == 0 && flandwithhero == 0) // for jump
            {
                if (lheros[0].y < this.ClientSize.Height - 140)
                {
                    lheros[0].y += 15;
                    if (lheros[0].y >= this.ClientSize.Height - 140)
                    {
                        lheros[0].y = this.ClientSize.Height - 140;
                    }
                }
            }
            else
            {
                if (flandwithhero == 1)
                {
                    //if (fdown == 0 && fup ==0)
                    //{
                    //    lheros[0].y += 5;
                    //}
                    if (lheros[0].y >= this.ClientSize.Height - 220) // lw y hero akbr mn land " helo nzl"
                    {
                        flandwithhero = 0;
                    }
                    if (lheros[0].y >= lland[0].rcDst.Y - 60 && fdown == 0)
                    {
                        lheros[0].y = lland[0].rcDst.Y - 60;
                    }
                }
                if (felevetorwithhero == 1)
                {
                    lheros[0].y += 15;
                    if (lheros[0].y >= lelevator[0].y - 60)
                    {
                        lheros[0].y = lelevator[0].y - 60;
                    }
                }
            }
        }
        void isheth() // le bulleut enemy 2 khbt fe hero
        {
            for (int i = 0; i < lbulitee.Count; i++)
            {
                if (lbulitee[i].x >= lheros[0].x - 39 && lbulitee[i].x <= lheros[0].x + 54)
                {
                    if (lbulitee[i].y >= lheros[0].y && lbulitee[i].y <= lheros[0].y + 80)
                    {
                        lbulitee.RemoveAt(i);
                        llife.RemoveAt(llife.Count - 1);
                        score -= 100;
                        if (llife.Count == 0)
                        {
                            flose = 1;
                        }
                        i--;
                    }
                }

            }
        }
        void ishitb() // lw 2tl enemys b bullet
        {
            for (int i = 0; i < lbulitshr.Count; i++)
            {
                for (int j = 0; j < lenemy1.Count; j++)
                {
                    if (lbulitshr[i].x >= lenemy1[0].x - 39 && lbulitshr[i].x <= lenemy1[0].x + 54)
                    {
                        if (lbulitshr[i].y >= lenemy1[0].y && lbulitshr[i].y <= lenemy1[0].y + 80)
                        {
                            cthit++;
                            createexplode();
                            lbulitshr.RemoveAt(i);
                            ctladder++;
                            score += 200;
                            if (ctladder == 1)
                            {
                                completeladder();
                            }
                            i--;

                        }
                    }
                }
                for (int j = 0; j < lenemy2.Count; j++)
                {
                    if (lbulitshr[i].x >= lenemy2[0].x - 39 && lbulitshr[i].x <= lenemy2[0].x + 54)
                    {
                        if (lbulitshr[i].y >= lenemy2[0].y && lbulitshr[i].y <= lenemy2[0].y + 80)
                        {
                            cthit++;
                            score += 200;
                            if (cthit >= 4)
                            {
                                createexplode2();
                                lbulitshr.RemoveAt(i);
                                i--;
                                score += 1000;
                                DrawDubb(this.CreateGraphics());
                                fwin = 1;
                                break;
                            }
                            lbulitshr.RemoveAt(i);

                        }
                    }
                }
            }
        }
        void ishitl()
        {
            for (int i = 0; i < lleserhr.Count; i++)
            {
                for (int j = 0; j < lenemy1.Count; j++)
                {
                    if (lleserhr[i].x >= lenemy1[0].x - lleserhr[i].lleserhr[lleserhr[0].currentleserr].Width && lleserhr[i].x <= lenemy1[0].x + 54)
                    {
                        if (lleserhr[i].y >= lenemy1[0].y && lleserhr[i].y <= lenemy1[0].y + 80)
                        {
                            createexplode();
                            lleserhr.RemoveAt(i);
                            ctladder++;
                            score += 200;
                            if (ctladder == 1)
                            {
                                completeladder();
                            }
                            i--;
                        }
                    }
                }
                for (int j = 0; j < lenemy1.Count; j++)
                {
                    if (lleserhr[i].x >= lenemy1[0].x - lleserhr[i].lleserhr[lleserhr[0].currentleserr].Width && lleserhr[i].x <= lenemy1[0].x + 54)
                    {
                        if (lleserhr[i].y >= lenemy1[0].y && lleserhr[i].y <= lenemy1[0].y + 80)
                        {
                            cthit++;
                            if (cthit >= 4)
                            {
                                createexplode2();
                                lleserhr.RemoveAt(i);
                                score += 1000;
                                DrawDubb(this.CreateGraphics());
                                fwin = 1;
                                i--;
                            }
                            lleserhr.RemoveAt(i);
                        }
                    }
                }

            }
        }
        private void Form1_Load1(object sender, EventArgs e)
        {
            off = new Bitmap(this.ClientSize.Width, this.ClientSize.Height);
            createhero();
            createback();
            createladder();
            createelevator();
            createland();
            createenemy1();
            createenemy2();
            createlife();
        }
        void createlife()
        {
            int xx2 = 0;
            for (int i = 0; i < 4; i++)
            {
                life pnn = new life();
                pnn.x = 50 + xx2;
                pnn.y = 20;
                Bitmap img = new Bitmap("life.png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.img = img;
                xx2 += pnn.img.Width + 5;
                llife.Add(pnn);
            }
        }
        void completeladder()
        {
            ladder pnn = new ladder();
            pnn.img = new Bitmap("fullladder.png");
            pnn.rcSrc = new Rectangle(0, 0, pnn.img.Width, pnn.img.Height);
            pnn.rcDst = new Rectangle(lland[0].rcDst.X + 500, ((this.ClientSize.Height - 140) - 200), 80, 250);
            lladder.Add(pnn);
        }
        void createbulitee() // bulet enemeyy
        {
            bulitee pnn = new bulitee();
            pnn.img = new Bitmap("b1.png");
            pnn.x = lenemy2[0].x - 20;
            pnn.y = lenemy2[0].y + 30;
            Color clr = pnn.img.GetPixel(0, 0);
            pnn.img.MakeTransparent(clr);
            lbulitee.Add(pnn);
        }
        void createenemy2()
        {
            enemy2 pnn = new enemy2();
            for (int k = 0; k < 6; k++)
            {
                Bitmap img = new Bitmap("enemye" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.lshoot.Add(img);
            }
            pnn.x = 2550;
            pnn.y = this.ClientSize.Height - 160;
            lenemy2.Add(pnn);
        }
        void createexplode() // for enemy 1
        {
            explode pnn = new explode();
            pnn.img = new Bitmap("exp1.png");
            pnn.x = lenemy1[0].x;
            pnn.y = lenemy1[0].y;
            Color clr = pnn.img.GetPixel(0, 0);
            pnn.img.MakeTransparent(clr);
            lexplode.Add(pnn);
            lenemy1.RemoveAt(0);
        }
        void createexplode2() // for enemy 2
        {
            explode pnn = new explode();
            pnn.img = new Bitmap("exp1.png");
            pnn.x = lenemy2[0].x;
            pnn.y = lenemy2[0].y;
            Color clr = pnn.img.GetPixel(0, 0);
            pnn.img.MakeTransparent(clr);
            lexplode.Add(pnn);
            lenemy2.RemoveAt(0);
        }
        void createhero()
        {
            hero pnn = new hero();
            pnn.x = 300;
            pnn.y = this.ClientSize.Height - 140;
            for (int k = 0; k < 5; k++)
            {
                Bitmap img = new Bitmap("heroidelr" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.idelr.Add(img);
            }
            for (int k = 0; k < 5; k++)
            {
                Bitmap img = new Bitmap("heroidell" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.idell.Add(img);
            }
            for (int k = 0; k < 10; k++)
            {
                Bitmap img = new Bitmap("runheror" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.runr.Add(img);
            }
            for (int k = 0; k < 10; k++)
            {
                Bitmap img = new Bitmap("runherol" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.runl.Add(img);
            }
            for (int k = 0; k < 9; k++)
            {
                Bitmap img = new Bitmap("jumpheror" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.jumpr.Add(img);
            }
            for (int k = 0; k < 9; k++)
            {
                Bitmap img = new Bitmap("jumpherol" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.jumpl.Add(img);
            }
            for (int k = 0; k < 12; k++)
            {
                Bitmap img = new Bitmap("doublejumpheror" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.jumpdr.Add(img);
            }
            for (int k = 0; k < 12; k++)
            {
                Bitmap img = new Bitmap("doublejumpherol" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.jumpdl.Add(img);
            }
            for (int k = 0; k < 1; k++)
            {
                Bitmap img = new Bitmap("shoothr" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.shootr.Add(img);
            }
            for (int k = 0; k < 1; k++)
            {
                Bitmap img = new Bitmap("shoothl" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.shootl.Add(img);

            }
            for (int k = 0; k < 2; k++)
            {
                Bitmap img = new Bitmap("down" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.down.Add(img);
            }
            lheros.Add(pnn);
        }
        void createback()
        {
            background pnn = new background();
            pnn.img = new Bitmap("back.png");
            pnn.rcSrc = new Rectangle(0, 0, this.ClientSize.Width, pnn.img.Height);
            pnn.rcDst = new Rectangle(0, 0, this.ClientSize.Width, this.ClientSize.Height);
            lback.Add(pnn);
        }
        void createbulitehr() // Bullet Hero Right
        {
            bulithr pnn = new bulithr();
            for (int k = 0; k < 4; k++)
            {
                Bitmap img = new Bitmap("bulitehr" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.lbulithr.Add(img);
            }
            pnn.x = lheros[0].x + lheros[0].shootr[0].Width - 10;
            pnn.y = lheros[0].y + 5;
            lbulitshr.Add(pnn);
        }
        void createbulitehl() // Bullet Hero Left
        {
            bulithl pnn = new bulithl();
            for (int k = 0; k < 4; k++)
            {
                Bitmap img = new Bitmap("bulitehl" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.lbulithl.Add(img);
            }
            pnn.x = lheros[0].x - 30;
            pnn.y = lheros[0].y + 5;
            lbulitshl.Add(pnn);
        }
        void createleserhr() // Lasser Hero Right
        {
            leserhr pnn = new leserhr();
            for (int k = 0; k < 13; k++)
            {
                Bitmap img = new Bitmap("laserr" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.lleserhr.Add(img);
            }
            pnn.x = lheros[0].x + lheros[0].shootr[0].Width - 10;
            pnn.y = lheros[0].y + 5;
            lleserhr.Add(pnn);
        }
        void createleserhl() // Lasser Hero Left
        {
            leserhl pnn = new leserhl();
            for (int k = 0; k < 13; k++)
            {
                Bitmap img = new Bitmap("laserl" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.lleserhl.Add(img);
            }
            pnn.x = lheros[0].x - 30;
            pnn.y = lheros[0].y + 5;
            lleserhl.Add(pnn);
        }
        void createladder() // donee
        {
            if (ctladder == 0) // enemy lsa 3aysh
            {
                ladder pnn = new ladder();
                pnn.img = new Bitmap("fullladder.png");
                pnn.rcSrc = new Rectangle(0, 0, pnn.img.Width, 30);
                pnn.rcDst = new Rectangle(1600, ((this.ClientSize.Height - 140) - 200), 80, 30);
                lladder.Add(pnn);
            }
            else // enemy mat ellader yzhr
            {
                ladder pnn = new ladder();
                pnn.img = new Bitmap("fullladder.png");
                pnn.rcSrc = new Rectangle(0, 0, pnn.img.Width, pnn.img.Height);
                pnn.rcDst = new Rectangle(1600, ((this.ClientSize.Height - 140) - 200), 80, 250);
                lladder.Add(pnn);
            }
        }
        void createelevator() //donee
        {
            elevator pnn = new elevator();
            pnn.img = new Bitmap("elevator.png");
            pnn.img.MakeTransparent(pnn.img.GetPixel(0, 0));
            pnn.x = 900;
            pnn.y = this.ClientSize.Height - 75;
            lelevator.Add(pnn);
        }
        void createland() // done
        {
            land pnn = new land();
            pnn.img = new Bitmap("land.png");
            pnn.rcSrc = new Rectangle(0, 0, pnn.img.Width, pnn.img.Width);
            pnn.rcDst = new Rectangle(1050, ((this.ClientSize.Height - 140) - 200), 640, 430);
            lland.Add(pnn);
        }
        void createenemy1() // enemy up
        {
            enemy1 pnn = new enemy1();
            for (int k = 0; k < 2; k++)
            {
                Bitmap img = new Bitmap("enemyf" + (k + 1) + ".png");
                Color clr = img.GetPixel(0, 0);
                img.MakeTransparent(clr);
                pnn.lenemy1.Add(img);
            }
            pnn.x = 1550;
            pnn.y = ((this.ClientSize.Height - 140) - 200) - 60;
            lenemy1.Add(pnn);
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            DrawDubb(e.Graphics);
        }
        void DrawDubb(Graphics g)
        {
            Graphics g2 = Graphics.FromImage(off);
            DrawScen(g2);
            g.DrawImage(off, 0, 0);
        }
        void DrawScen(Graphics g2)
        {
            if (fwin == 0 && flose == 0)
            {
                g2.Clear(Color.Black);
                for (int i = 0; i < lback.Count; i++) // draw aktr mn background
                {
                    if (lback[i].rcSrc.X + ClientSize.Width > lback[i].img.Width)
                    {
                        //1
                        int cxRem = lback[i].img.Width - lback[i].rcSrc.X;
                        Rectangle Src1 = new Rectangle(lback[i].rcSrc.X, 0, cxRem, lback[0].img.Height);
                        Rectangle Dst1 = new Rectangle(0, 0, cxRem, ClientSize.Height);
                        g2.DrawImage(lback[i].img, Dst1, Src1, GraphicsUnit.Pixel);
                        //2
                        int cxRem2 = ClientSize.Width - cxRem;
                        Rectangle src2 = new Rectangle(0, 0, cxRem2, lback[0].img.Height);
                        Rectangle Dst2 = new Rectangle(cxRem, 0, cxRem2, ClientSize.Height);
                        g2.DrawImage(lback[i].img, Dst2, src2, GraphicsUnit.Pixel);
                    }
                    else
                    {
                        g2.DrawImage(lback[i].img, lback[i].rcDst, lback[i].rcSrc, GraphicsUnit.Pixel);
                    }
                }

                if (fidelr == 1)
                {
                    g2.DrawImage(lheros[0].idelr[lheros[0].currentidelr], lheros[0].x, lheros[0].y);
                }
                if (fidell == 1)
                {
                    g2.DrawImage(lheros[0].idell[lheros[0].currentidell], lheros[0].x, lheros[0].y);
                }
                if (frunr == 1)
                {
                    g2.DrawImage(lheros[0].runr[lheros[0].currentrunr], lheros[0].x, lheros[0].y);
                }
                if (frunl == 1)
                {
                    g2.DrawImage(lheros[0].runl[lheros[0].currentrunl], lheros[0].x, lheros[0].y);
                }
                if (fjumpr == 1)
                {
                    g2.DrawImage(lheros[0].jumpr[lheros[0].currentjumpr], lheros[0].x, lheros[0].y);
                }
                if (fjumpl == 1)
                {
                    g2.DrawImage(lheros[0].jumpl[lheros[0].currentjumpl], lheros[0].x, lheros[0].y);
                }
                if (fjumpdr == 1)
                {
                    g2.DrawImage(lheros[0].jumpdr[lheros[0].currentjumpdr], lheros[0].x, lheros[0].y);
                }
                if (fjumpdl == 1)
                {
                    g2.DrawImage(lheros[0].jumpdl[lheros[0].currentjumpdl], lheros[0].x, lheros[0].y);
                }
                if (fshootr == 1)
                {
                    g2.DrawImage(lheros[0].shootr[0], lheros[0].x, lheros[0].y);
                }
                if (fshootl == 1)
                {
                    g2.DrawImage(lheros[0].shootl[0], lheros[0].x, lheros[0].y);
                }
                if (fdown == 1)
                {
                    g2.DrawImage(lheros[0].down[0], lheros[0].x, lheros[0].y);
                }
                if (fup == 1)
                {
                    g2.DrawImage(lheros[0].down[0], lheros[0].x, lheros[0].y);
                }

                //hero//
                for (int i = 0; i < lbulitshl.Count; i++)
                {
                    g2.DrawImage(lbulitshl[i].lbulithl[lbulitshl[i].currentbulitl], lbulitshl[i].x, lbulitshl[i].y);
                }
                for (int i = 0; i < lbulitshr.Count; i++)
                {
                    g2.DrawImage(lbulitshr[i].lbulithr[lbulitshr[i].currentbulitr], lbulitshr[i].x, lbulitshr[i].y);
                }
                for (int i = 0; i < lleserhl.Count; i++)
                {
                    g2.DrawImage(lleserhl[i].lleserhl[lleserhl[i].currentleserl], lleserhl[i].x, lleserhl[i].y);
                }
                for (int i = 0; i < lleserhr.Count; i++)
                {
                    g2.DrawImage(lleserhr[i].lleserhr[lleserhr[i].currentleserr], lleserhr[i].x, lleserhr[i].y);
                }
                for (int i = 0; i < lelevator.Count; i++)
                {
                    g2.DrawImage(lelevator[i].img, lelevator[i].x, lelevator[i].y);
                }
                for (int i = 0; i < lland.Count; i++)
                {
                    g2.DrawImage(lland[i].img, lland[i].rcDst, lland[i].rcSrc, GraphicsUnit.Pixel);
                }
                for (int i = 0; i < lenemy1.Count; i++)
                {
                    g2.DrawImage(lenemy1[0].lenemy1[lenemy1[0].currentenemy1], lenemy1[0].x, lenemy1[0].y);
                }
                for (int i = 0; i < lenemy2.Count; i++)
                {
                    g2.DrawImage(lenemy2[0].lshoot[lenemy2[0].currentenemy2], lenemy2[0].x, lenemy2[0].y);
                }
                for (int i = 0; i < lexplode.Count; i++)
                {
                    g2.DrawImage(lexplode[i].img, lexplode[i].x, lexplode[i].y);
                }
                for (int i = 0; i < lbulitee.Count; i++)
                {
                    g2.DrawImage(lbulitee[i].img, lbulitee[i].x, lbulitee[i].y);
                }
                if (ctladder == 0)
                {
                    g2.DrawImage(lladder[0].img, lladder[0].rcDst, lladder[0].rcSrc, GraphicsUnit.Pixel);
                } // draw lader w enemy 3aysh
                if (ctladder >= 1)
                {
                    g2.DrawImage(lladder[1].img, lladder[1].rcDst, lladder[1].rcSrc, GraphicsUnit.Pixel);
                } // draw lader w enemy mayt
                for (int i = 0; i < llife.Count; i++)
                {
                    g2.DrawImage(llife[i].img, llife[i].x, llife[i].y);
                }
                Font F = new Font("System", 15);
                g2.DrawString("your score = " + score, F, Brushes.White, this.ClientSize.Width - 200, 20);
            }
            else
            {
                if (fwin == 1)
                {
                    Font F = new Font("System", 20);
                    // Font F2 = new Font("System", 60);
                    Bitmap imgw = new Bitmap("win.png");
                    g2.DrawImage(imgw, 0, 0, this.Width, this.Height);
                    g2.DrawString("your score = " + score, F, Brushes.Red, this.ClientSize.Width - 350, 20);
                    //  g2.DrawString("WIN " , F2 , Brushes.White, this.ClientSize.Width/2 - 100, this.ClientSize.Height / 2);
                }
                if (flose == 1)
                {
                    Font F = new Font("System", 20);
                    Bitmap imgl = new Bitmap("gameover.jpg");
                    g2.DrawImage(imgl, 0, 0, this.Width, this.Height);
                    g2.DrawString("your score = " + score, F, Brushes.Red, this.ClientSize.Width - 350, 20);
                }

            }
        }
    }
}
