using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace CustomControls.ModernControls
{
    [DefaultEvent("_TextChanged")]
    public partial class ModernTextBox : UserControl
    {
        #region -> Fields
        //Fields
        private Color borderColor = Color.MediumSlateBlue;
        private Color borderFocusColor = Color.HotPink;
        private int borderSize = 2;
        private bool underlinedStyle = false;
        private bool isFocused = false;
        private bool removeNewline = false;

        private int borderRadius = 0;
        private Color placeholderColor = Color.DarkGray;
        private string placeholderText = "";
        private bool isPlaceholder = false;
        private bool isPasswordChar = false;
        private bool layoutChanged = false;

        //Events
        public event EventHandler _TextChanged;

        // Cached render point
        private Rectangle rectBorderSmooth;
        private Rectangle rectBorder;
        private int smoothSize;

        private GraphicsPath pathBorderSmooth;
        private GraphicsPath pathBorder;
        private GraphicsPath pathTxt;

        #endregion

        //-> Constructor
        public ModernTextBox()
        {
            //Created by designer
            InitializeComponent();
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.DoubleBuffer, true);
        }

        #region -> Properties
        [Category("RJ Code Advance")]
        public Color BorderColor
        {
            get { return borderColor; }
            set
            {
                borderColor = value;
                this.Invalidate();
            }
        }

        [Category("RJ Code Advance")]
        public Color BorderFocusColor
        {
            get { return borderFocusColor; }
            set { borderFocusColor = value; }
        }

        [Category("RJ Code Advance")]
        public int BorderSize
        {
            get { return borderSize; }
            set
            {
                if (value >= 1)
                {
                    borderSize = value;
                    layoutChanged = true;
                    this.Invalidate();
                }
            }
        }

        [Category("RJ Code Advance")]
        public bool UnderlinedStyle
        {
            get { return underlinedStyle; }
            set
            {
                underlinedStyle = value;
                this.Invalidate();
            }
        }

        [Category("RJ Code Advance")]
        public bool RemoveNewline
        {
            get { return removeNewline; }
            set
            {
                removeNewline = value;
            }
        }

        [Category("RJ Code Advance")]
        public bool PasswordChar
        {
            get { return isPasswordChar; }
            set
            {
                isPasswordChar = value;
                if (!isPlaceholder)
                    internalTextBox.UseSystemPasswordChar = value;
            }
        }

        [Category("RJ Code Advance")]
        public bool Multiline
        {
            get { return internalTextBox.Multiline; }
            set { internalTextBox.Multiline = value; }
        }

        [Category("RJ Code Advance")]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set
            {
				try
				{
					base.BackColor = value;
                    internalTextBox.BackColor = value;
				}
				catch (ArgumentException) { return; }
            }
        }

        [Category("RJ Code Advance")]
        public override Color ForeColor
        {
            get { return base.ForeColor; }
            set
            {
                base.ForeColor = value;
                internalTextBox.ForeColor = value;
            }
        }

        [Category("RJ Code Advance")]
        public override Font Font
        {
            get { return base.Font; }
            set
            {
                base.Font = value;
                internalTextBox.Font = value;
                if (this.DesignMode)
                    UpdateControlHeight();
            }
        }

        [Category("RJ Code Advance")]
        public string Texts
        {
            get
            {
                if (isPlaceholder) return "";
                else return internalTextBox.Text;
            }
            set
            {
                RemovePlaceholder();
                string val = value;
                if (removeNewline) { val = val.Replace("\n", "").Replace("\r", ""); ; }
                internalTextBox.Text = val;
                
            }
        }

        [Category("RJ Code Advance")]
        public int BorderRadius
        {
            get { return borderRadius; }
            set
            {
                if (value >= 0)
                {
                    borderRadius = value;
                    layoutChanged = true;
                    this.Invalidate();//Redraw control
                }
            }
        }

        [Category("RJ Code Advance")]
        public Color PlaceholderColor
        {
            get { return placeholderColor; }
            set
            {
                placeholderColor = value;
                if (isPlaceholder)
                    internalTextBox.ForeColor = value;
            }
        }

        [Category("RJ Code Advance")]
        public string PlaceholderText
        {
            get { return placeholderText; }
            set
            {
                placeholderText = value;
                internalTextBox.Text = "";
                SetPlaceholder();
            }
        }

        #endregion

        #region -> Overridden methods
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            layoutChanged = true;
            Invalidate();
            if (this.DesignMode)
                UpdateControlHeight();
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            UpdateControlHeight();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics graph = e.Graphics;
            if (borderRadius > 1)//Rounded TextBox
            {
                //-Fields
                if (layoutChanged) 
                { 
                    RefreshDataPoints();
                    this.Region = new Region(pathBorderSmooth); // Set the rounded region of UserControl
                }
                using (Pen penBorderSmooth = new Pen(this.Parent.BackColor, smoothSize))
                using (Pen penBorder = new Pen(borderColor, borderSize))
                {
                    //-Drawing
                    if (borderRadius > 15) SetTextBoxRoundedRegion(); // Set the rounded region of TextBox component
                    if (layoutChanged) { layoutChanged = false; }
                    graph.SmoothingMode = SmoothingMode.AntiAlias;
                    penBorder.Alignment = System.Drawing.Drawing2D.PenAlignment.Center;
                    if (isFocused) penBorder.Color = borderFocusColor;

                    if (underlinedStyle) //Line Style
                    {
                        //Draw border smoothing
                        graph.DrawPath(penBorderSmooth, pathBorderSmooth);
                        //Draw border
                        graph.SmoothingMode = SmoothingMode.None;
                        graph.DrawLine(penBorder, 0, this.Height - 1, this.Width, this.Height - 1);
                    }
                    else //Normal Style
                    {
                        //Draw border smoothing
                        graph.DrawPath(penBorderSmooth, pathBorderSmooth);
                        //Draw border
                        graph.DrawPath(penBorder, pathBorder);
                    }
                }

            }
            else //Square/Normal TextBox
            {
                //Draw border
                using (Pen penBorder = new Pen(borderColor, borderSize))
                {
                    if (layoutChanged)
                    {
                        this.Region = new Region(this.ClientRectangle);
                        layoutChanged = false;
                    }
                    penBorder.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;
                    if (isFocused) penBorder.Color = borderFocusColor;

                    if (underlinedStyle) //Line Style
                        graph.DrawLine(penBorder, 0, this.Height - 1, this.Width, this.Height - 1);
                    else //Normal Style
                        graph.DrawRectangle(penBorder, 0, 0, this.Width - 0.5F, this.Height - 0.5F);
                }
            }
        }
        #endregion

        #region -> Private methods
        private void SetPlaceholder()
        {
            if (string.IsNullOrWhiteSpace(internalTextBox.Text) && placeholderText != "")
            {
                isPlaceholder = true;
                internalTextBox.Text = placeholderText;
                internalTextBox.ForeColor = placeholderColor;
                if (isPasswordChar)
                    internalTextBox.UseSystemPasswordChar = false;
            }
        }

        private void RemovePlaceholder()
        {
            if (isPlaceholder && placeholderText != "")
            {
                isPlaceholder = false;
                internalTextBox.Text = "";
                internalTextBox.ForeColor = this.ForeColor;
                if (isPasswordChar)
                    internalTextBox.UseSystemPasswordChar = true;
            }
        }        

        private void RefreshDataPoints()
        {
            rectBorderSmooth = this.ClientRectangle;
            rectBorder = Rectangle.Inflate(rectBorderSmooth, -borderSize, -borderSize);
            smoothSize = borderSize > 0 ? borderSize : 1;
            pathBorderSmooth?.Dispose();
            pathBorderSmooth = GetFigurePath(rectBorderSmooth, borderRadius);
            pathBorder?.Dispose();
            pathBorder = GetFigurePath(rectBorder, borderRadius - borderSize);
        }

        private GraphicsPath GetFigurePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float curveSize = radius * 2F;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void SetTextBoxRoundedRegion()
        {
            if (layoutChanged)
            {
                pathTxt?.Dispose();
                int effectiveBorderRadius = Multiline
                    ? borderRadius - borderSize
                    : borderSize * 2;
                pathTxt = GetFigurePath(internalTextBox.ClientRectangle, effectiveBorderRadius);
                internalTextBox.Region = new Region(pathTxt);
            }
        }

        private void UpdateControlHeight()
        {
            if (internalTextBox.Multiline == false)
            {
                int txtHeight = TextRenderer.MeasureText("Text", this.Font).Height + 1;
                internalTextBox.Multiline = true;
                internalTextBox.MinimumSize = new Size(0, txtHeight);
                internalTextBox.Multiline = false;

                this.Height = internalTextBox.Height + this.Padding.Top + this.Padding.Bottom;
            }
        }
        #endregion

        #region -> TextBox events
        private void internalTextBox_TextChanged(object sender, EventArgs e)
        {
			if (isPlaceholder) return;
            if (_TextChanged != null)
                _TextChanged.Invoke(sender, e);
        }
        private void internalTextBox_Click(object sender, EventArgs e)
        {
            this.OnClick(e);
        }
        private void internalTextBox_MouseEnter(object sender, EventArgs e)
        {
            this.OnMouseEnter(e);
        }
        private void internalTextBox_MouseLeave(object sender, EventArgs e)
        {
            this.OnMouseLeave(e);
        }
        private void internalTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.OnKeyPress(e);
        }

        private void internalTextBox_Enter(object sender, EventArgs e)
        {
            isFocused = true;
            this.Invalidate();
            RemovePlaceholder();
        }

        private void internalTextBox_Leave(object sender, EventArgs e)
        {
            isFocused = false;
            this.Invalidate();
            SetPlaceholder();
        }
        ///::::+
        #endregion
    }
}
