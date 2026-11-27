using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.KortelyovDN.Sprint5.Task0.V17.Lib;

namespace Tyuiu.KortelyovDN.Sprint5.Task0.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]  
        public void CheckedExistsFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask0.txt");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }
    }
}