using System;
using System.IO;
using System.Linq;
using ObjectFinder;
using ObjectFinder.Services;
using ObjectFinder.View;

internal class Program
{
    private static void Main(string[] args)
    {
        string file;
        
        try
        {
            if (args.Length > 0)
                file = args[0];
            else
                file = Directory.GetFiles(AppContext.BaseDirectory, "*Data.txt").FirstOrDefault();

            if(string.IsNullOrWhiteSpace(file) || !File.Exists(file))
                throw new FileNotFoundException("No data file found");
                
            IDataSource source = new FileDataService(file);
            var app = new App(source, new ConsoleAppUserInterface());
            app.Run();

        }
        catch(Exception ex)
        {
            Console.Error.WriteLine(ex.Message);    
        }
    }
}