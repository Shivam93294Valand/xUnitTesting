using Microsoft.AspNetCore.Mvc;
using WebApplication_Calc.Controllers;
using Moq;
using WebApplication_Calc.Services;

namespace TestProject1
{
    public class CalcControllerTest
    {
        [Fact]
        public void Add_ValidInput()
        {
            Mock<INotificationService> mockNotificationService = new Mock<INotificationService>();
            mockNotificationService.Setup(x => x.SendNotification(It.IsAny<string>())).Verifiable();
            int a = 10, b = 20, ans = 30;

            var controller = new CalcController(mockNotificationService.Object);

            var res = controller.Add(10, 20) as OkObjectResult;

            Assert.NotNull(res);

            Assert.Equal(ans, res.Value);
            mockNotificationService.Verify(x => x.SendNotification(It.IsAny<string>()), Times.Once);
        }

        //[Fact]
        //public void Add_ValidInput_Check()
        //{
        //    int a = 10, b = 20, ans = 18;

        //    var controller = new CalcController();

        //    var res = controller.Add(10, 20) as OkObjectResult;

        //    Assert.NotNull(res);

        //    Assert.Equal(ans, res.Value);
        //}

        //[Fact]
        //public void Add_Check()
        //{
        //    int a = -8, b = 14;
        //    string ans = "Number must be possitive";

        //    var controller = new CalcController();

        //    var res = controller.Add(-8, 14) as BadRequestObjectResult;

        //    Assert.NotNull(res);

        //    Assert.Equal(ans, res.Value);
        //}

        //[Theory]
        //[ClassData(typeof(SampleData))]
        //public void Discount_Check(double price, double persentage, object expectedOutput)
        //{
        //    var controller = new CalcController();

        //    var res = controller.Discount(price, persentage);


        //}

        //public class SampleData : IEnumerable<object[]>
        //{
        //    public IEnumerator<object[]> GetEnumerator()
        //    {
        //        yield return new object[] GetEnumrator(100m, 10m, 90.0);
        //        yield return new object[] GetEnumrator(100m, 101m, 80.0);
        //        yield return new object[] GetEnumrator();
        //    }
        //}
    }
}
