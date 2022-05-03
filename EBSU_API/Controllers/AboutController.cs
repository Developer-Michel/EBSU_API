using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using EBSU_API.Models;
using EBSU_API.Services;
using EBSUStandardLibrary.Models;
using EBSUStandardLibrary.Utilities.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace EBSU_API.Controllers
{
    public class AboutController : Controller
    {
        private readonly DWHContext _context;

        public AboutController(DWHContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("")]
        public IActionResult About()
        {
            AboutViewModel vm = new AboutViewModel();
            var proc = Process.GetCurrentProcess();
            var mem = proc.WorkingSet64;
            var cpu = proc.TotalProcessorTime;
            Debug.WriteLine("My process used working set {0:n3} K of working set and CPU {1:n} msec",
                mem / 1024.0, cpu.TotalMilliseconds);
            return View(vm);
        }
        [HttpGet]
        [Route("GetMemoryUse")]
        public IActionResult GetMemoryUse()
        {
            var proc = Process.GetCurrentProcess();
            var mem = proc.WorkingSet64;
            var maxMem = proc.MaxWorkingSet;
            return Ok(WebHelper.Instance.SerializeObject(mem / 1024.0/1000));
        }
        [HttpGet]
        [Route("GetCompanyDataTime")]
        public IActionResult GetCompanyDataTime()
        {
            var TimeNow=DateTime.Now;
            DateTime a = DateTime.UtcNow;
            var oldestTime = new DateTime(a.Year, a.Month, a.Day, a.Hour, a.Minute, 0, a.Kind).AddMinutes(-30);
            Debug.WriteLine(oldestTime);
            var timeByMinuteFromDB = _context.CompanyTimeData.ToList()
                .Where(x => x.Time >= oldestTime && Environment.MachineName == x.MachineName).GroupBy(
                    x =>
                    {
                        var stamp = new DateTime(x.Time.Year, x.Time.Month, x.Time.Day, x.Time.Hour, x.Time.Minute, 0, x.Time.Kind);
                        stamp = stamp.AddMinutes(-(stamp.Minute % 1));
                        stamp = stamp.AddMilliseconds(-stamp.Millisecond - 1000 * stamp.Second);
                        return stamp;
                    }).Select(cl => new TimeByMinutePassed()
            {
                CurrentTime = cl.First().Time.ToString("MM/dd/yyyy hh:mm tt"),
                AverageTime = Convert.ToInt32(cl.Average(c => c.WaitTimeMs))
            }).ToList();
            var vm = new CompanyDataVM(TimeNow);
            foreach (var i in timeByMinuteFromDB)
            {
                vm.TimeByMinutePassed[i.CurrentTime] = i.AverageTime;
            }
            return Ok(JsonConvert.SerializeObject(vm));
        }
    }

    public class CompanyDataVM
    {
        public Dictionary<string,int> TimeByMinutePassed = new Dictionary<string, int>();

        public CompanyDataVM(DateTime oldestTime)
        {
            for (var i = 1; i <= 30; i++)
            {
                var currentMinute = oldestTime.AddMinutes(-i).ToString("MM/dd/yyyy hh:mm tt");
                TimeByMinutePassed.Add(currentMinute,0);
            }

        }
    }

    public struct TimeByMinutePassed
    {
        public string CurrentTime;
        public int AverageTime;


    }
    public class AboutViewModel
    {
       IConfigurationRoot appSettings { get; set; }

       public string sqlServer;
       public string sapDatabase;
        public string version;
        public string sqlUser;

        public AboutViewModel()
        {
            var configurationBuilder = new ConfigurationBuilder();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            configurationBuilder.AddJsonFile(path, false);
            appSettings = configurationBuilder.Build();
            sqlServer = appSettings["SQLServer"];
            sapDatabase= appSettings["SAPDatabase"];
            sqlUser = appSettings["SQLUser"];

        }
    }
}
