using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace MatchingApp
{
    public partial class MainForm : Form
    {
        private TableLayoutPanel LeftPanel;
        private Panel RightPanel;
        private PolygonPointsMaker myPPM;
        private Color rightPanelColor;
        private Color leftPanelColor;
        private Random rand = new Random(Environment.TickCount);
        private int winningIndex = -1;
        private List<CustomShapeButtonDetails> shapeButtonDetails;
        // list of available colors and numbers of sides
        private List<Color> availableColors = new List<Color>
        {
            ColorTranslator.FromHtml("#de0a26"),//Red,
            ColorTranslator.FromHtml("#ffde21"),//Yellow,
            ColorTranslator.FromHtml("#0000ff"),//Blue,
            ColorTranslator.FromHtml("#ff5f1f"),//Orange, // red + yellow
            ColorTranslator.FromHtml("#0b6623"),//Green, // yellow + blue
            ColorTranslator.FromHtml("#cc8899"),//Purple, // blue + red
            ColorTranslator.FromHtml("#895129"),//Brown, // orange + blue
            ColorTranslator.FromHtml("#00ffff"),//Cyan, // blue + green
            ColorTranslator.FromHtml("#b5ff00"),//Lime, // green + yellow
            ColorTranslator.FromHtml("#fd3db5"),//Magenta, // purple + red
            ColorTranslator.FromHtml("#ffc0cb"),//Pink, // magenta + white
            ColorTranslator.FromHtml("#000000"),//White,
            ColorTranslator.FromHtml("#ffffff"),//Black,
            ColorTranslator.FromHtml("#3f3f3f")//Gray
        };
        private List<int> availableSides = new List<int> { 3, 4, 5, 6 };

        public MainForm()
        {
            InitializeComponent();

            this.Width = 950;
            this.Height = 950;

            rand = new Random(Environment.TickCount);
            rightPanelColor = ColorTranslator.FromHtml("#f5ebd8");
            leftPanelColor = ColorTranslator.FromHtml("#ecdddc");

            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Matching Application";

            InitializeContextMenu();
            InitializeMainMenuPage();
        }

        private void InitializeContextMenu()
        {
            ContextMenuStrip contextMenu = new ContextMenuStrip();
            ToolStripMenuItem newGameItem = new ToolStripMenuItem("New Game");
            ToolStripMenuItem exitGameItem = new ToolStripMenuItem("Exit Game");
            newGameItem.Click += newGameClickEvent;
            exitGameItem.Click += exitGameClickEvent;
            contextMenu.Items.Add(newGameItem);
            contextMenu.Items.Add(exitGameItem);
            this.ContextMenuStrip = contextMenu;
        }

        private void InitializeMainMenuPage()
        {
            Button newGameButton = new Button();
            Button exitGameButton = new Button();

            newGameButton.Text = "New Game";
            newGameButton.Width = 200;
            newGameButton.Height = 50;
            newGameButton.Top = (this.ClientSize.Height / 2) - newGameButton.Height - 10;
            newGameButton.Left = (this.ClientSize.Width / 2) - (newGameButton.Width / 2);
            newGameButton.Click += newGameClickEvent;

            exitGameButton.Text = "Exit Game";
            exitGameButton.Width = 200;
            exitGameButton.Height = 50;
            exitGameButton.Top = (this.ClientSize.Height / 2) + 10;
            exitGameButton.Left = (this.ClientSize.Width / 2) - (exitGameButton.Width / 2);
            exitGameButton.Click += exitGameClickEvent;

            this.Controls.Add(newGameButton);
            this.Controls.Add(exitGameButton);
        }

        private void InitializePlayingArena()
        {
            Random rand = new Random(Environment.TickCount);
            winningIndex = -1;
            CreatePanels();
            shapeButtonDetails = new List<CustomShapeButtonDetails>();

            // generate 16 random shape and colors for buttons on the left panel
            int i = 0;
            while (i < 16)
            {
                // randomize filler
                int index = rand.Next(availableColors.Count);
                Color fillColor = availableColors[index];
                // randomize border
                index = rand.Next(availableColors.Count);
                Color borderColor = availableColors[index];
                // randomize border
                index = rand.Next(availableSides.Count);
                int numberOfSides = availableSides[index];

                CustomShapeButtonDetails shapeButton = new CustomShapeButtonDetails(numberOfSides
                    , fillColor
                    , borderColor);
                // check for uniqueness
                if (shapeButtonDetails.Exists(sbd => sbd.NumberOfSides == shapeButton.NumberOfSides
                    && sbd.FillColors == shapeButton.FillColors
                    && sbd.BorderColors == shapeButton.BorderColors))
                {
                    continue;
                }
                else
                {
                    shapeButtonDetails.Add(shapeButton);
                    i++;
                }
            }

            winningIndex = rand.Next(shapeButtonDetails.Count);

            InitializeRightPanel();
            InitializeLeftPanelButtons();
        }

        private void CreatePanels()
        {
            // left panel
            LeftPanel = new TableLayoutPanel();
            LeftPanel.Width = this.ClientSize.Width / 4 * 3;
            LeftPanel.Dock = DockStyle.Left;
            LeftPanel.BackColor = leftPanelColor;
            LeftPanel.ColumnCount = 4;
            LeftPanel.RowCount = 4;
            for (int i = 0; i < LeftPanel.ColumnCount; i++)
            {
                LeftPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            }
            for (int j = 0; j < LeftPanel.RowCount; j++)
            {
                LeftPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
            }
            // right panel
            RightPanel = new Panel();
            RightPanel.Width = this.ClientSize.Width / 4;
            RightPanel.Dock = DockStyle.Right;
            RightPanel.BackColor = rightPanelColor;

            this.Controls.Add(LeftPanel);
            this.Controls.Add(RightPanel);
        }

        private void InitializeLeftPanelButtons()
        {
            // fill each cell with a button
            int counter = 0;
            for (int row = 0; row < LeftPanel.RowCount; row++)
            {
                for (int col = 0; col < LeftPanel.ColumnCount; col++)
                {
                    CustomShapeButton btn = new CustomShapeButton(shapeButtonDetails[counter].NumberOfSides
                        , shapeButtonDetails[counter].FillColors
                        , shapeButtonDetails[counter].BorderColors
                        , counter);
                    btn.Dock = DockStyle.Fill;
                    btn.BackColor = leftPanelColor;
                    btn.ForeColor = leftPanelColor;

                    LeftPanel.Controls.Add(btn, col, row);

                    // this part of logic is required to be defined here, else it will stay as blank grey box
                    // i am not creating new function for this as it uses btn variable directly
                    btn.DoPaint = delegate (PaintEventArgs e)
                    {
                        myPPM = new PolygonPointsMaker(btn.Details.NumberOfSides, btn.Width, btn.Height);
                        Graphics g = e.Graphics;
                        g.Clear(leftPanelColor);
                        Pen pen = new Pen(btn.Details.BorderColors, 6);
                        Brush brush = new SolidBrush(btn.Details.FillColors);
                        pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Solid;
                        g.DrawPolygon(pen, myPPM.PolygonPoints.ToArray());
                        g.FillPolygon(brush, myPPM.PolygonPoints.ToArray());
                    };

                    btn.Click += LeftPanelButtonsClickEvent;

                    counter++;

                }
            }
        }

        private void InitializeRightPanel()
        {
            myPPM = new PolygonPointsMaker(shapeButtonDetails[winningIndex].NumberOfSides
                , RightPanel.Width
                , RightPanel.Height);

            using (Graphics g = RightPanel.CreateGraphics())
            {
                g.Clear(rightPanelColor);
                Pen pen = new Pen(shapeButtonDetails[winningIndex].BorderColors, 10);
                Brush brush = new SolidBrush(shapeButtonDetails[winningIndex].FillColors);
                pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
                g.DrawPolygon(pen, myPPM.PolygonPoints.ToArray());
                g.FillPolygon(brush, myPPM.PolygonPoints.ToArray());
            }
        }
        /// <summary>
        /// event handler for new game click event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void newGameClickEvent(object sender, EventArgs e)
        {
            this.Controls.Clear();
            InitializePlayingArena();
        }
        /// <summary>
        /// event handler for exit game click event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void exitGameClickEvent(object sender, EventArgs e)
        {
            Application.Exit();
        }
        /// <summary>
        /// event handler for left panel buttons click event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LeftPanelButtonsClickEvent(object sender, EventArgs e)
        {
            if (((CustomShapeButton)sender).Index == winningIndex)
            {
                if (MessageBox.Show("Congratulations! You found the matching shape! New game?"
                    , "YAY!"
                    , MessageBoxButtons.YesNo
                    , MessageBoxIcon.None) == DialogResult.Yes)
                {
                    this.Controls.Clear();
                    InitializePlayingArena();
                }
                else
                {
                    MessageBox.Show("Bye!"
                    , "see you!"
                    , MessageBoxButtons.OK
                    , MessageBoxIcon.Information);
                    Application.Exit();
                }
            }
            else
            {
                MessageBox.Show("Sorry, that's not the matching shape. Try again!"
                    , "OH, NO!"
                    , MessageBoxButtons.OK
                    , MessageBoxIcon.Error);
            }
        }
    }
}
