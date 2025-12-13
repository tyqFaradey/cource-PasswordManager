using System.Runtime.InteropServices;
using System.Security;

namespace Helpers;

public class SecureStringHelper
{
    public static bool AreEqual(SecureString? ss1, SecureString? ss2)
    {
        if (ss1 == null || ss2 == null) return false;
        if (ss1.Length != ss2.Length) return false;

        var bstr1 = IntPtr.Zero;
        var bstr2 = IntPtr.Zero;

        try
        {
            // не защищено
            bstr1 = Marshal.SecureStringToBSTR(ss1);
            bstr2 = Marshal.SecureStringToBSTR(ss2);

            var length = Marshal.ReadInt32(bstr1, -4);
            
            for (var i = 0; i < length; i++)
            {
                var byte1 = Marshal.ReadByte(bstr1, i);
                var byte2 = Marshal.ReadByte(bstr2, i);
                if (byte1 != byte2) return false;
            }

            return true;
        }
        finally
        {
            if (bstr1 != IntPtr.Zero) Marshal.ZeroFreeBSTR(bstr1);
            if (bstr2 != IntPtr.Zero) Marshal.ZeroFreeBSTR(bstr2);
            // теперь защищено
        }
    }
    
    public static string ConvertToUnsecureString(SecureString? securePassword)
    {
        if (securePassword == null) return string.Empty;

        var unmanagedString = IntPtr.Zero;
        try
        {
            unmanagedString = Marshal.SecureStringToGlobalAllocUnicode(securePassword);
            return Marshal.PtrToStringUni(unmanagedString);
        }
        finally
        {
            Marshal.ZeroFreeGlobalAllocUnicode(unmanagedString);
        }
    }
}