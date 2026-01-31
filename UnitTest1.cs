using Xunit;
using Lab3;

namespace Lab3Test
{
    public class UnitTest1
    {
        [Fact]
        public void Min_TwoNumbers_ReturnsSmaller()
        {
  
            MinLib lib = new MinLib();
            double a = 5;
            double b = 3;

            double result = lib.Min(a, b);

            Assert.Equal(3, result);
        }

        [Fact]
        public void Min_ThreeNumbers_ReturnsSmallest()
        {
            
            MinLib lib = new MinLib();
            double a = 5;
            double b = 3;
            double c = 1;

            double result = lib.Min(a, b, c);

            Assert.Equal(1, result);
        }
    }
}
