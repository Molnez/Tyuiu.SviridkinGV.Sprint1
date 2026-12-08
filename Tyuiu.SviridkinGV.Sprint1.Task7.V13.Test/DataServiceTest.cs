using Tyuiu.SviridkinGV.Sprint1.Task7.V13.Lib;

namespace Tyuiu.SviridkinGV.Sprint1.Task7.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double x = 1;
            double y = 2;
            double wait = 0.978;
            var res = ds.Calculate(x, y);
            Assert.AreEqual(wait, res);
        }
    }
}