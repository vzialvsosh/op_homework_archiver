using System.Diagnostics.Metrics;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ArchiverApp;

public static class Archiver
{
    public static string CompressString(string inputLine)
    {
        char lastC = '\0';
        int curCnt = 0;
        StringBuilder output = new StringBuilder("");
        char c = '\0';
        for (int i = 0; i < inputLine.Length; ++i)
        {
            c = inputLine[i];
            if (lastC == '\0')
            {
                lastC = c;
                curCnt++;
                continue;
            }
            if (c != lastC)
            {
                Archiver.WriteRun(output, lastC, curCnt);
                curCnt = 1;
                lastC = c;
                continue;
            }
            curCnt += 1;
        }
        Archiver.WriteRun(output, c, curCnt);
        // Console.WriteLine(inputLine);
        // Console.WriteLine(output);
        return output.ToString();
    }

    public static string DecompressString(string inputLine)
    {
        StringBuilder output = new StringBuilder();
        // Console.WriteLine(inputLine);
        int i = 0;
        int count = 0;
        while (i < inputLine.Length)
        {
            count = 0;
            while (i < inputLine.Length && !Char.IsDigit(inputLine[i]))
            {
                if (inputLine[i] == '\\')
                {
                    output.Append(inputLine[i + 1]);
                    i += 2;
                }
                else output.Append(inputLine[i++]);
            }
            if (i >= inputLine.Length) break;
            while (i < inputLine.Length && Char.IsDigit(inputLine[i]))
            {
                count = count * 10 + (int)(inputLine[i++] - '0');
            }
            if (inputLine[i] == '\\')
            {
                if (i == inputLine.Length - 1)
                {
                    for (int j = 0; j < count; j++) output.Append('\\');
                    i++;
                }
                else if (i < inputLine.Length - 2 && !Char.IsDigit(inputLine[i + 2]))
                {
                    for (int j = 0; j < count; j++) output.Append('\\');
                    i++;
                }
                else
                {
                    for (int j = 0; j < count; j++) output.Append(inputLine[i + 1]);
                    i += 2;
                }
            }
            else
            {
                for (int j = 0; j < count; j++) output.Append(inputLine[i]);
                i++;
            }
        }
        // Console.WriteLine(output);
        return output.ToString();
    }

    public static void WriteRun(StringBuilder output, char symbol, int count)
    {
        if (Char.IsDigit(symbol)) // && lastC != '\\')
        {
            if (count == 1) output.Append(String.Format("\\{0}", symbol));
            else output.Append(String.Format("{0}\\{1}", count, symbol));;
        }
        else
        {
            if (count == 1) output.Append(String.Format("{0}", symbol));
            else output.Append(String.Format("{0}{1}", count, symbol));;
        }
        return;
    }
}
