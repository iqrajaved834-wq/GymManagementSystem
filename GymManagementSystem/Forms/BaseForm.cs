namespace GymManagementSystem.Forms
{
    public abstract partial class BaseForm : Form
    {
        protected virtual void SetFormProperties()
        {
            this.BackColor = Color.White;
        }

        protected abstract void InitializeUI();
    }
}