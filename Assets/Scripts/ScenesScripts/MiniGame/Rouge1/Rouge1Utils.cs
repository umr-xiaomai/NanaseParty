using System.Numerics;

namespace ScenesScripts.MiniGame.Rouge1
{
    public class Rouge1Utils
    {
        public static string FormatBigInteger (BigInteger number)
        {
            if (number < 1000)
            {
                return number.ToString();
            }

            if (number < 1000000) // 小于百万用k单位
            {
                BigInteger thousands = number / 100;
                double result = (double)thousands / 10;
                // 处理整数情况（如1000显示1k而不是1.0k）
                if (number % 1000 == 0)
                {
                    return (number / 1000).ToString() + "k";
                }
                return result.ToString("0.##") + "k";
            }
            else // 百万及以上用m单位
            {
                BigInteger millions = number / 100000;
                double result = (double)millions / 10;
                // 处理整数情况（如1000000显示1m而不是1.0m）
                if (number % 1000000 == 0)
                {
                    return (number / 1000000).ToString() + "m";
                }
                return result.ToString("0.##") + "m";
            }
        }
    }

}