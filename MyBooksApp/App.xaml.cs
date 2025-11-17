using Microsoft.EntityFrameworkCore;
using MyBooksData.Data;
using MyBooksData.Data.Repository;

namespace MyBooksApp
{
    public partial class App : Application
    {
        public static BookRepository BookRepository;
        public static AuthorRepository AuthorRepository;
        public static UserRepository UserRepository;
        public static CategoryRepository CategoryRepository;


        public App()  //mohem
        {
            InitializeComponent();
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1JEaF5cXmRCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdmWXldcHRVRWJeVkJ/WEdWYEk=");

            DbContextOptionsBuilder dbContextOptionsBuilder = new DbContextOptionsBuilder();
            dbContextOptionsBuilder.UseSqlite($"Filename={GetDatabasePath()}", x => x.MigrationsAssembly(nameof(MyBooksData)));
            MyDbContext myDbContext = new(dbContextOptionsBuilder.Options);
            BookRepository = new(myDbContext);
            AuthorRepository = new(myDbContext);
            UserRepository = new(myDbContext);
            CategoryRepository = new(myDbContext);

            MainPage = new NavigationPage(new MainPage());
        }

        public static string GetDatabasePath()
        {
            var databasePath = "";
            var databaseName = "Maui.db3";

            if (DeviceInfo.Platform == DevicePlatform.Android)
            {
                databasePath = Path.Combine(FileSystem.AppDataDirectory, databaseName);
            }
            if (DeviceInfo.Platform == DevicePlatform.iOS)
            {
                SQLitePCL.Batteries_V2.Init();
                databasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "..", "Library", databaseName); ;
            }

            return databasePath;
        }
    }
}

