using Tyuiu.SviridkinGV.Sprint1.Task2.V1.Lib;

namespace Tyuiu.SviridkinGV.Sprint1.Task2.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int x = 10;
            var res = ds.ConvertKmToM(x);
            Assert.AreEqual(6.215, res);
        }
    }
}