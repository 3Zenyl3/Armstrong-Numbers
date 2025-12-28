public static class ArmstrongNumbers
{
    public static bool IsArmstrongNumber(int number)
    {
        double res = 0;
        string strnum = Convert.ToString(number);
        int length = strnum.Length;
        if (length == 1)
        {
            return true;
        }
        for (int i = 0; i < length; i++)
        {
            int digit = strnum[i]-'0';
            res += Math.Pow(digit, length);
        }
        return res == number;
    }
}
