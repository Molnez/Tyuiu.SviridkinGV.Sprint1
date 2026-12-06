using Tyuiu.SviridkinGV.Sprint1.Task0.V23.Lib;
namespace Tyuiu.SviridkinGV.Sprint1.Task0.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckGetResultValid()
        {
            DataService ds = new DataService();
            int res = ds.GetResult();
            Assert.AreEqual(13, res);
        }
    }
}