using System;
using System.Linq;
using EBSU_API.Models;
using EBSU_API.Models.DataWareHouseModels;

namespace EBSU_API.Helpers
{
    public class GeneratorHelper
    {
        private static Random random = new Random();
        public static string GenerateRandomTenCharLongString()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, 10)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        public static string GenerateUniqueRandomTenCharLongString()
        {
            using DWHContext context = new DWHContext();
            bool isUnique = false;
            var usedCode = context.UniqueTenCharCode;
            string code = "";
            while (!isUnique)
            {
                code = GenerateRandomTenCharLongString();
                if (!usedCode.Any(x => x.UniqueCode == code))
                    isUnique=true;

            }

            usedCode.Add(new UniqueTenCharCode() {UniqueCode = code});
            context.SaveChanges();
            return code;
        }
    }
}
