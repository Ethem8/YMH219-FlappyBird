using System.Windows.Forms;

namespace FlappyBird
{
    /// <summary>
    /// Titremesiz çizim için çift tamponlama (double buffering) açık bir panel.
    /// </summary>
    public class GamePanel : Panel
    {
        public GamePanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            UpdateStyles();
        }
    }
}
