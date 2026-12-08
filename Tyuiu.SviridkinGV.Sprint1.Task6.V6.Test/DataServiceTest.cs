using Tyuiu.SviridkinGV.Sprint1.Task6.V6.Lib;

namespace Tyuiu.SviridkinGV.Sprint1.Task6.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidString()
        {
            DataService ds = new DataService();
            string strTest = "Привет мир";
            string res = ds.DeleteFirstLetter(strTest);
            string wait = "ривет ир";
            Assert.AreEqual(wait, res);
        }
    }
}