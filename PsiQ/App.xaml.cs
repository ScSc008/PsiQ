using System;
using System.Windows;
using PsiQ.Data;
using Microsoft.EntityFrameworkCore;

namespace PsiQ
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var context = new Context())
            {
                context.Database.Migrate();
            }
        }
    }
}
