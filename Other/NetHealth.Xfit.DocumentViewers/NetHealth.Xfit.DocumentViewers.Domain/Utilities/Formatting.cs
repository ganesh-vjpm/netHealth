using System;
using System.Text.RegularExpressions;
using NetHealth.WoundExpert.Collections;
using NSoup;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    /// <summary>
    /// Provides functions to format strings
    /// </summary>  
    public class Formatting
    {
        /// <summary>
        /// Takes a SQL string and replaces any bad characters in it. 
        /// </summary>
        /// <param name="badSql">The SQL String to format</param>
        /// <returns>A Valid SQL string</returns>
        public static string SqlSafe(string badSql)
        {
            return badSql.Replace("'", "''");
        }

        /// <summary>
        /// Function takes JavaScript code and replaces any special characters with their
        /// javascript escaped equivalent
        /// </summary>
        /// <param name="badCode">Javascript code to format</param>
        /// <returns>Javascript code with special characters escaped</returns>
        public static string JSSafe(string badCode)
        {
           

            if (!string.IsNullOrEmpty(badCode))
            {
                var validCode = badCode;
                validCode = validCode.Replace(@"\", @"\\");
                validCode = validCode.Replace(Environment.NewLine, @"\n");
                validCode = validCode.Replace(@"""", @"\""");
                validCode = validCode.Replace(@"'", @"\'");

                return validCode;
            }
            else
                return badCode;
        }

        /// <summary>
        /// Takes a string and turns it into a valid CSS class name
        /// </summary>
        /// <param name="badClassName">The string to convert</param>
        /// <returns>A string with all spaces removed, all bad characters replaced by "-" and any dashes on the end removed</returns>
        public static string CSS_Safe(string badClassName)
        {
            if (!string.IsNullOrEmpty(badClassName))
            {
                var validClassName = badClassName;
                validClassName = validClassName.Replace(" ", "");
                validClassName = validClassName.Replace("(", "-");
                validClassName = validClassName.Replace(")", "-");
                validClassName = validClassName.Replace("/", "-");
                validClassName = validClassName.Replace(@"\", "-");
                validClassName = validClassName.TrimEnd('-');
                return validClassName;
            }
            return string.Empty;
        }

        /// <summary>
        /// Formats a measurement as CM or MM depending on CM_or_MM. Rounds to 1 decimal place.
        /// <para>CM_or_MM = 0 for CM, CM_or_MM = 1 for MM</para>
        /// </summary>
        /// <param name="measurement">The value to convert</param>
        /// <param name="CM_or_MM">0 if measurement should be CM, 1 if measurement should be MM. Should normally be equal to the facility setting.</param>
        /// <param name="conversionType">Specify whether to convert for Length, Area, or Volume</param>
        /// <returns>The converted measurement</returns>
        public static float? ConvertFromMetricUnit(float? measurement, int CM_or_MM, MetricConversionType conversionType)
        {
            if (measurement == null) return null;
            
                if (CM_or_MM == 0)
                    return (float) Math.Round((float) measurement/(int) conversionType, 2);
                else
                    return (float) Math.Round((float) measurement, 1);
          
        }

        public static double? ConvertFromMetricUnit(double? measurement, int CM_or_MM, MetricConversionType conversionType)
        {
            if (measurement == null) return null;

            if (CM_or_MM == 0)
                return (double)Math.Round((double)measurement / (int)conversionType, 2);
            else
                return (double)Math.Round((double)measurement, 1);
        }


        /// <summary>
        /// Formats a measurement as CM or MM depending on CM_or_MM.
        /// <para>CM_or_MM = 0 for CM, CM_or_MM = 1 for MM</para>
        /// </summary>
        /// <param name="measurement">The value to convert</param>
        /// <param name="CM_or_MM">0 if measurement should be CM, 1 if measurement should be MM. Should normally be equal to the facility setting.</param>
        /// <param name="conversionType">Specify whether to convert for Length, Area, or Volume</param>
        /// <returns>The converted measurement</returns>
        public static float? ConvertToMetricUnit(float? measurement, int CM_or_MM, MetricConversionType conversionType)
        {
            if (measurement == null) return null;
            if (CM_or_MM == 0)
                return (float)measurement * (int)conversionType;
            else
                return measurement;

        }

        public static double? ConvertToMetricUnit(double? measurement, int CM_or_MM, MetricConversionType conversionType)
        {
            if (measurement == null) return null;
            if (CM_or_MM == 0)
                    return (double) measurement*(int) conversionType;
                else
                    return measurement;
           
        }

        /// <summary>
        /// Gets the correct lable for metric units
        /// <para>CM_or_MM = 0 for CM, CM_or_MM = 1 for MM</para>
        /// </summary>
        /// <param name="CM_or_MM">0 if measurement should be CM, 1 if measurement should be MM. Should normally be equal to the facility setting.</param>
        /// <param name="conversionType">Specify whether to return label for Length, Area, or Volume</param>
        /// <returns>The correct metric label</returns>
        public static string GetMetricUnit(int CM_or_MM, MetricConversionType conversionType)
        {
            var result = string.Empty;

            if (CM_or_MM == 0)
                result = "cm";
            else
                result = "mm";

            switch (conversionType)
            {
                case MetricConversionType.Area:
                    result += "&#178;";
                    break;
                case MetricConversionType.Volume:
                    result += "&#179;";
                    break;
            }
            return result;
        }


        /// <summary>
        /// Gets the correct label for metric units
        /// </summary>
        /// <param name="UseCentimeters">True if measurement should be CM, Flase if measurement should be MM.</param>
        /// <param name="conversionType">Specify whether to return label for Length, Area, or Volume</param>
        /// <returns>The correct metric label</returns>
        public static string GetMetricUnit(bool UseCentimeters, MetricConversionType conversionType)
        {
          return GetMetricUnit(UseCentimeters ? 0 : 1, conversionType);
        }

        /// <summary>
        /// Method takes -1, 0, or 1 and returns Yes, No, or N/a
        /// </summary>
        /// <param name="num">The value to convert</param>
        /// <returns>The correct Yes, No or N/A depending on num</returns>
        public static string ReturnYesNoValue(int num)
        {
            switch (num)
            {
                case -1:
                    return "Yes";
                case 0:
                    return "No";
                case 1:
                    return "N/A";
            }
            return string.Empty;
        }

        /// <summary>
        /// Resolve Hardcoded Values for Radio Button Lists not in the codetables
        /// To Be used when turning values entered from radiobuttons extracted from the database
        /// Into a text string for historical displays.  
        /// Most of them are stored in the database as -1, 0, or 1, which translate to
        /// Y, N, or N/A
        /// </summary>
        /// <param name="num"></param>
        /// <returns>String containing Y, N, or N/A</returns>
        public static string ReturnYesNoValue(int? num)
        {
            switch (num)
            {
                case -1:
                    return "Yes";

                case 0:
                    return "No";

                case 1:
                    return "N/A";
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// Replacement for facility.getcodevalue(YesNo, codevalue) Used on dropdown lists
        /// </summary>
        /// <param name="num">value from database table that was linked to tbl_code_yesno</param>
        /// <returns>Human readable string for use on details pages.</returns>
        public static string ReturnYesNoValueForDDL(int? num)
        {

            switch (num)
            {
                case -1:
                    return "Yes";
                case 0:
                    return "No";
                case 1:
                    return "";

                default:
                    return string.Empty;
            }
        }

        public static string ReturnYesNoValueLabel(bool? yesNo, string yesLabel = "Yes", string noLabel = "No")
        {
            string value = string.Empty;
            if (yesNo.HasValue)
            {
                if (yesNo.Value)
                    value = yesLabel;
                else
                    value = noLabel;
            }
            return value;
        }

        /// <summary>
        /// Function replaces line breaks in text with an HTML BR tag
        /// </summary>
        /// <param name="txt">The string to replace line breaks in</param>
        /// <returns>A string with BR s instead of normal line breaks</returns>
        public static string ReplaceLineBreaksForHTML(string txt)
        {
            if (string.IsNullOrWhiteSpace(txt)) return string.Empty;
            var tempReplace = txt.Replace(Environment.NewLine, "<BR />");
            tempReplace = tempReplace.Replace("\n", "<BR />");
         
          return tempReplace;
        }     

        public static bool? ToNullableBool(string str)
        {

            return bool.TryParse(str, out var resultBool) ? resultBool : (bool?)null;
           
        }

        public static int? ToNullableInt(string str)
        {
           
            return int.TryParse(str, out var resultInt) ? resultInt : (int?)null;
       
        }

        public static int? ToNullableInt(object obj)
        {
           
           return int.TryParse(obj.ToString(), out var testInt) ? testInt : (int?)null;
        }

       
        public static int? ToNullableInt(short intSixteen)
        {
            return int.TryParse(intSixteen.ToString(), out var testInt) ? testInt : (int?)null;
        }

        public static DateTime? ToNullableDateTime(object obj)
        {
           
            return DateTime.TryParse(obj.ToString(), out var TestDate)?TestDate:(DateTime?) null;
        }

        public static DateTime? ToNullableDateTime(string str)
        {
            return DateTime.TryParse(str, out var TestDate) ? TestDate : (DateTime?)null;
        }

        public static float? ToNullableFloat(object obj)
        {
            if (obj != null && float.TryParse(obj.ToString(), out var testFloat))
                return testFloat;
            else
                return null;
        }

        public static double? ToNullableDouble(object obj)
        {
           if (obj != null && double.TryParse(obj.ToString(), out var testDouble))
                return testDouble;
            else
                return null;
        }


        /// <summary>
        /// Use in place of expressions like
        /// if (nullableIntVariable != null)
        ///   myDropDownList.SelectedValue = nullableIntVariable.Value.ToString();
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string NullableIntToString(int? str)
        {
            if (str != null)
                return str.Value.ToString();
            else
                return string.Empty;
        }

        public static string NullableFloatToString(float? str)
        {
            if (str != null)
                return str.Value.ToString();
            else
                return string.Empty;
        }
        
        public static string NullableDoubleToString(double? str)
        {
            if (str != null)
                return str.Value.ToString();
            else
                return string.Empty;
        }

        public static string NullableDateTimeToString(DateTime? str)
        {
            if (str != null)
                return str.Value.ToShortDateString();
            else
                return string.Empty;
        }

        public static string ToPhoneNumber(string strIn)
        {
         

            if (strIn.Length != 10)
                return strIn;
            else
                return string.Format("({0}) {1}-{2}", strIn.Substring(0, 3), strIn.Substring(3, 3), strIn.Substring(6));

         
        }


        /// <summary>
        /// Converts string value of textbox to a nullable decimal for database use.
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static decimal? ToNullableDecimal(string str)
        {        
            return decimal.TryParse(str, out var resultDec)?resultDec:(decimal?) null;
        }



        /// <summary>
        /// Used on details pages to generate a display value for a data item saved from a textbox.
        /// </summary>
        /// <remarks>This was promoted to Formatting.cs from Woundassessmentdetails.aspx.cs 1/2/2007</remarks>
        /// <param name="IncomingValue">Nullable bool representing a saved checkbox value.</param>
        /// <returns>Yes if true, No if false, blank if Null</returns>
        public static string NullableBoolToYesNo(bool? IncomingValue)
        {
            if (IncomingValue == null)
                return string.Empty;
            else
            {
                if (IncomingValue.Value)
                    return "Yes";
                else
                    return "No";
            }
        }

      public static string GetControlID(string inputName)
      {
         var strParts = inputName.Split('$');

        return strParts[strParts.Length - 1];
      }

      /// <summary>
      /// Nullables the decimal to string.
      /// </summary>
      /// <param name="str">The STR.</param>
      /// <returns></returns>
      public static string NullableDecimalToString(decimal? str)
      {
          if (str.HasValue)
          {
              return str.Value.ToString("0.00");
          }
          return string.Empty;
      }

      /// <summary>
      /// Combinds checkbox answers into a singe comma delimited string
      /// </summary>
      /// <param name="values">
      /// Odd Value is type of Boolean (If Checkbox is checked)
      /// Even Value is type of String (Checkbox Text)
      /// </param>
      /// <returns>Checkbox Answers</returns>
      public static string CheckboxAnswers(params object[] values)
      {
            var results = string.Empty;
          for (int i = 0; i < values.Length; i = i + 2)
          {
              if (values[i] != null && values[i+1] != null  && (bool)values[i] == true)
              {
                  results += string.Format(", {0}", values[i + 1]);
              }
          }

          if (results.Length >= 2)
              return results.Substring(2);

          return results;

      }

        public static string Sanitize(string value)
        {

            var whitelist = new NSoup.Safety.Whitelist().AddTags("br");
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            //Regex to capture "</" characters and keep reading the characters that come after
            string lessThanOrReplace = @"</(?![^<]*>)";

            //handle the </ cases
            MatchCollection validReplacements = Regex.Matches(value, lessThanOrReplace);
            var outputValue = value;
            foreach (Match m in validReplacements)
            {
                outputValue = Regex.Replace(value, lessThanOrReplace, "<&#8725; ");
            }
            return NSoupClient.Clean(outputValue, whitelist);
        }

        public static string SetFirstLetterToLower(string data)
        {
            if(!string.IsNullOrWhiteSpace(data) && data.Length > 1)
            {
                return char.ToLower(data[0]) + data.Substring(1);
            }

            return data;
        }
    }
}