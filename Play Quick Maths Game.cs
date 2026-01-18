using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsoleApp1
{
    public partial class Play_Quick_Maths_Game : Form
    {
        public Play_Quick_Maths_Game()
        {
            InitializeComponent();
        }

        private void Yes_Click(object sender, EventArgs e)
        {
            Game_Logic.LoadGame(UserName.Text);
                UserName.Text = string.Empty;   
        }

        private void No_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LeaderBoard_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Game_Logic.ShowLeaderBoard(),"Leaderboard",MessageBoxButtons.OK,MessageBoxIcon.Information);
            
        }

        private void UserName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
