using System.Windows;

namespace CoworkingIS
{
    public partial class App : Application
    {
        protected override void OnExit(ExitEventArgs e)
        {
            // ✅ Принудительно закрываем все подключения к БД
            try
            {
                var context = new CoworkingDBEntities();
                context.Database.Connection.Close();
                context.Dispose();
            }
            catch { }

            base.OnExit(e);
        }
    }
}