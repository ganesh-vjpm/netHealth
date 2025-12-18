using Castle.Components.DictionaryAdapter.Xml;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using NetHealth.WoundExpert.ExtensionMethods;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Domain.Models.Documents;
using Newtonsoft.Json;
using NSoup;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Formatting = NetHealth.Xfit.DocumentViewers.Domain.Formatting;

namespace NetHealth.Xfit.DocumentViewers.HtmlHelpers
{
    public static class HtmlHelpers
    {
        public const string LabelKey = "LabelText";
        public const string IdKey = "Id";


        private static IHtmlContent GetColumnFormat(string value, object additionalviewData) {

            if (string.IsNullOrWhiteSpace(value)) return new HtmlString(string.Empty);

            var json = JsonConvert.SerializeObject(additionalviewData);
            var dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);

            var viewData =additionalviewData as Dictionary<string,object>;

            var labelText = dictionary.ContainsKey(LabelKey) && !string.IsNullOrWhiteSpace(dictionary[LabelKey]) ? $"<strong>{dictionary[LabelKey]}</strong>: " :string.Empty;

            var id = dictionary.ContainsKey(IdKey) ? dictionary[IdKey] : string.Empty;

            var format = $"<div id = \"{id}\" class=\" pb-1\">{labelText}<span>{value}</span></div>";

            return new HtmlString(format);
        }
        public static IHtmlContent DisplayFormattedString(this IHtmlHelper htmlHelper, string value, object additionalviewData)
        {
            return GetColumnFormat(value, additionalviewData);
        }


        public static IHtmlContent GetPainAssessmentImage(this IHtmlHelper htmlHelper, string locations)
        {
            SKCanvas canvas = null;
            SKImage finalImage = null;
            SKData data = null;

            try
            {
                var dir = Path.Combine(Environment.CurrentDirectory, "wwwroot", "img", "Pain.gif");
                var image = System.IO.File.ReadAllBytes(dir);

                using SKBitmap bmp = SKBitmap.Decode(image);
                {
                    // Create a surface with the same dimensions as the bitmap
                    using (SKSurface surface = SKSurface.Create(new SKImageInfo(bmp.Width, bmp.Height)))
                    {
                        canvas = surface.Canvas;

                        // Draw the original image on the canvas
                        canvas.DrawBitmap(bmp, 0, 0);
                        var points = locations.Split(new Char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

                        int count = 1;

                        // Create paint objects for points and text
                        using SKPaint redCirclePaint = new SKPaint
                        {
                            Style = SKPaintStyle.Fill,
                            Color = SKColors.Red
                        };

                        using SKPaint textPaint = new SKPaint
                        {
                            Color = SKColors.Red,
                            IsAntialias = true
                        };

                        using SKFont textFont = new SKFont
                        {
                            Size = 12
                        };

                        foreach (var point in points)
                        {
                            var coord = point.Split(',');

                            //Sometimes the applet saved out 0,0 even though no points were made.
                            //Points with a 0 x coordinate are ignored by the applet, so they are ignored here as well.
                            if (int.TryParse(coord[0], out int x) && int.TryParse(coord[1], out int y) && x > 0)
                            {
                                canvas.DrawCircle(x + 3, y + 3, 3, redCirclePaint);
                                canvas.DrawText(count.ToString(), x + 2, y - 6, SKTextAlign.Center, textFont, textPaint);
                            }

                            count++;
                        }

                        // Create an image from the surface and encode it
                        finalImage = surface.Snapshot();
                        data = finalImage.Encode(SKEncodedImageFormat.Jpeg, 90);

                        var base64 = Convert.ToBase64String(data.ToArray());
                        var imgSrc = $"data:image/jpg;base64,{base64}";
                        return new HtmlString($"<img src=\"{imgSrc}\"></script>");
                    }
                }
            }
            catch (Exception ex)
            {
                var noImg = Path.Combine(Environment.CurrentDirectory, "wwwroot", "img", "ImageFileNotFound.png");
                return new HtmlString($"<img src=\"{noImg}\"></script>");
            }
            finally
            {
                if (canvas != null)
                {
                    canvas.Dispose();
                }

                if (finalImage != null)
                {
                    finalImage.Dispose();
                }

                if (data != null)
                {
                    data.Dispose();
                }
            }
        }

        public static IHtmlContent GetUrlorContent<TModel>(this IHtmlHelper<TModel> helper, string url, string linktype) where TModel : BaseDocumentModel
        { 
            if (string.IsNullOrWhiteSpace(url)) return new HtmlString(string.Empty);
            if (helper.ViewData.Model.IsPdf)
            {
                var urlpart = url.Replace("~/", string.Empty);
                var fullUrl = helper.ViewData.Model.ExternalUrl.EndsWith("/") ? $"{helper.ViewData.Model.ExternalUrl}{urlpart}" : $"{helper.ViewData.Model.ExternalUrl}/{urlpart}";

                if (linktype.Equals("stylesheet", StringComparison.InvariantCultureIgnoreCase))
                    return new HtmlString($"<link rel=\"{linktype}\" href=\"{fullUrl}\" />");
                else if (linktype.Equals("img", StringComparison.InvariantCultureIgnoreCase))
                    return new HtmlString($"<img src=\"{fullUrl}\"/>");
             
             return new HtmlString(url);

            }
            var path = Path.Combine(Environment.CurrentDirectory, "wwwroot");

            var filepath= url.Replace('/', Path.DirectorySeparatorChar).Replace("~", path);
           
            if (linktype.Equals("stylesheet", StringComparison.InvariantCultureIgnoreCase))
            {
                var css = File.ReadAllText(filepath);
                return new HtmlString($"<style>{css}</style>");
            }
            else if (linktype.Equals("img", StringComparison.InvariantCultureIgnoreCase))
            { 
                var image = File.ReadAllBytes(filepath);
                var base64 = Convert.ToBase64String(image);
                var ext = Path.GetExtension(filepath).Replace(".", "");
                var imgSrc = $"data:image/{ext};base64,{base64}";
                return new HtmlString($"<img src=\"{imgSrc}\"></script>");
            }

            return new HtmlString(url);
        }

        public static IHtmlContent GetSplitPropertyName<TModel, TValue>(this IHtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> property)
        {
            var name = helper.ViewData.ModelMetadata.Name;
            MemberExpression memberExpression = property.Body as MemberExpression;
            var attr = memberExpression.Member.GetCustomAttribute<DisplayAttribute>();
            if (attr != null)
            {
                return new HtmlString(attr.Name);
            }
            else return new HtmlString(string.Join(' ', Regex.Split(name, @"(?<!^)(?=[A-Z])")));
        }

        public static IHtmlContent GetSplitPropertyName(this IHtmlHelper htmlHelper)
        {
            var meta = htmlHelper.ViewData.ModelMetadata;
            var name = meta.Name;
            var k = meta.GetDisplayName();
            if (name.Equals(k))
            {
                return new HtmlString(string.Join(' ', Regex.Split(name, @"(?<!^)(?=[A-Z])")));
            }
            else return new HtmlString(k);
        }

        public static IHtmlContent GetIDFromProperty(this IHtmlHelper htmlHelper)
        {
            var meta = htmlHelper.ViewData.ModelMetadata;
           
            return new HtmlString(meta.Name);
        }

        public static IHtmlContent GetOtherValue<TModel, TValue>(this IHtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> property, string otherValue, object additionalviewData = null) 
        {
            var value = property.Compile().Invoke(helper.ViewData.Model) as string;

            var memberExpression = (MemberExpression)property.Body;
            var name = memberExpression.Member.Name;
           
            var dictionary = new Dictionary<string, string>();
            helper.ViewData.ModelMetadata.GetMetadataForProperty(typeof(TModel), name);
            if (additionalviewData != null)
            {
                var json = JsonConvert.SerializeObject(additionalviewData);
                dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
            }

            if (!dictionary.ContainsKey(LabelKey))
            {
                var attr = memberExpression.Member.GetCustomAttribute<DisplayAttribute>();

                var label = name;
                if (string.IsNullOrWhiteSpace(attr?.Name) || name.Equals(attr.Name))
                {
                    label = string.Join(' ', Regex.Split(name, @"(?<!^)(?=[A-Z])"));
                }
                else label = attr.Name;

                dictionary.TryAdd(LabelKey, label);
            }

            dictionary.TryAdd(IdKey, name);

            if (!string.IsNullOrWhiteSpace(value) && value.Equals("Other", StringComparison.InvariantCultureIgnoreCase))
                value = $"Other: {otherValue}";


            return GetColumnFormat(value,dictionary);
        }

        public static IHtmlContent GetOtherValueOnly<TModel, TValue>(this IHtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> property, string otherValue) 
        {
            var value = property.Compile().Invoke(helper.ViewData.Model) as string;

            if (!string.IsNullOrWhiteSpace(value) && value.Equals("Other", StringComparison.InvariantCultureIgnoreCase))
                return new HtmlString(otherValue ?? string.Empty);

            return new HtmlString(value ?? string.Empty);
        }

        /// <summary>
        /// Displays option list items as comma-separated text, similar to DisplayCheckboxAnswers but for List<OptionListBaseModel>
        /// </summary>
        public static IHtmlContent DisplayOptionListAnswers<TModel>(this IHtmlHelper<TModel> helper, List<OptionListBaseModel> optionList)
            where TModel : BaseDocumentModel
        {
            if (optionList == null || !optionList.Any())
                return new HtmlString(string.Empty);

            var combinedResult = optionList
                .Where(option => option != null && !string.IsNullOrEmpty(option.OptionText))
                .Select(option => option.OptionText)
                .Aggregate("", (acc, text) => string.IsNullOrEmpty(acc) ? text : $"{acc}, {text}");

            return new HtmlString($"<span>{combinedResult}</span>");
        }

        /// <summary>
        /// Displays option list items one per line (like legacy repeater behavior) instead of comma-separated
        /// </summary>
        public static IHtmlContent DisplayOptionListAnswersPerLine<TModel>(this IHtmlHelper<TModel> helper, List<OptionListBaseModel> optionList)
            where TModel : BaseDocumentModel
        {
            if (optionList == null || !optionList.Any())
                return new HtmlString(string.Empty);

            var validOptions = optionList
                .Where(option => option != null && !string.IsNullOrEmpty(option.OptionText))
                .Select(option => option.OptionText)
                .ToList();

            if (!validOptions.Any())
                return new HtmlString(string.Empty);

            var htmlBuilder = new StringBuilder();
            foreach (var option in validOptions)
            {
                htmlBuilder.AppendLine($"<div>{option}</div>");
            }

            return new HtmlString(htmlBuilder.ToString());
        }

        /// <summary>
        /// Displays a value with label only if the value is not null/empty
        /// </summary>
        public static IHtmlContent DisplayValueWithLabelIfNotEmpty<TModel, TValue>(this IHtmlHelper<TModel> helper, 
            Expression<Func<TModel, TValue>> expression, string label = null)
            where TModel : BaseDocumentModel
        {
            var fieldValue = expression.Compile().Invoke(helper.ViewData.Model);
            var displayLabel = label ?? helper.DisplayNameFor(expression).ToString();
            
            if (HasValue(fieldValue))
            {
                var valueSpan = helper.DisplayValueOnlySpan(expression);
                return new HtmlString($"<div><span class=\"fw-bold\">{displayLabel}:</span> {valueSpan}</div>");
            }
            
            return HtmlString.Empty;
        }

        /// <summary>
        /// Displays numeric value with unit only if value exists
        /// </summary>
        public static IHtmlContent DisplayValueWithUnitIfNotEmpty<TModel, TValue>(this IHtmlHelper<TModel> helper, 
            Expression<Func<TModel, TValue>> expression, string unit)
            where TModel : BaseDocumentModel
        {
            var fieldValue = expression.Compile().Invoke(helper.ViewData.Model);
            
            if (HasValue(fieldValue))
            {
                var valueSpan = helper.DisplayValueOnlySpan(expression);
                return new HtmlString($"{valueSpan} {unit}");
            }
            
            return HtmlString.Empty;
        }

        /// <summary>
        /// Helper method to check if a value has meaningful content
        /// </summary>
        private static bool HasValue<T>(T value)
        {
            if (value == null) return false;
            if (value is string str) return !string.IsNullOrWhiteSpace(str);
            return !EqualityComparer<T>.Default.Equals(value, default(T));
        }

        /// <summary>
        /// Helper method to check if a boolean value is true
        /// </summary>
        private static bool IsTrue<T>(T value)
        {
            if (value is bool boolValue) return boolValue;
            if (value != null && value.GetType() == typeof(bool?))
            {
                var nb = (System.Nullable<bool>)(object)value;
                return nb.HasValue && nb.Value;
            }
            return false;
        }

        /// <summary>
        /// Displays a property in a 2-column Bootstrap format (label | value) without colons
        /// Also handles DisplayCheckboxAnswersWithLabel-style logic with params object[] values
        /// Also handles GetOtherValue logic when otherValue parameter is provided
        /// </summary>
        public static IHtmlContent DisplayAs2ColumnFormat<TModel, TProperty>(this IHtmlHelper<TModel> helper, 
            Expression<Func<TModel, TProperty>> expression, string otherValue = null, params object[] values)
            where TModel : BaseDocumentModel
        {
            var model = helper.ViewData.Model;
            var labelName = helper.DisplayNameFor(expression).ToString();
            
            string displayValue = string.Empty;

            // If values are provided, use DisplayCheckboxAnswersWithLabel logic
            if (values != null && values.Length > 0)
            {
                // Process pairs of values (boolean condition, string text) using LINQ
                var combinedResult = values
                    .Chunk(2) // Group into pairs
                    .Where(pair => pair.Length == 2) // Ensure we have complete pairs
                    .Where(pair => EvaluateCondition(pair[0], model) && !string.IsNullOrEmpty(pair[1]?.ToString()))
                    .Select(pair => pair[1]?.ToString())
                    .Where(text => !string.IsNullOrEmpty(text))
                    .Aggregate("", (acc, text) => string.IsNullOrEmpty(acc) ? text : $"{acc}, {text}");
                
                displayValue = combinedResult;
            }
            else
            {
                // Get the property value directly
                var func = expression.Compile();
                var value = func(model);

                // Handle different property types
                if (value is List<OptionListBaseModel> optionList)
                {
                    if (optionList != null && optionList.Any())
                    {
                        displayValue = optionList
                            .Where(option => option != null && !string.IsNullOrEmpty(option.OptionText))
                            .Select(option => option.OptionText)
                            .Aggregate("", (acc, text) => string.IsNullOrEmpty(acc) ? text : $"{acc}, {text}");
                    }
                }
                else if (value is OptionListBaseModel optionSingle)
                {
                    if(optionSingle != null && !string.IsNullOrEmpty(optionSingle.OptionText))
                    {
                        if (optionSingle.OptionText.Equals("Other", StringComparison.InvariantCultureIgnoreCase) && 
                            !string.IsNullOrWhiteSpace(otherValue))
                        {
                            displayValue = otherValue;
                        }
                        else
                        {
							displayValue = optionSingle.OptionText;
						}
                    }
                }

                else if (value is bool boolValue)
                {
                    displayValue = boolValue ? "Yes" : "No";
                }
                else if (value != null)
                {
                    displayValue = value.ToString();

                    // Handle GetOtherValue logic
                    if (!string.IsNullOrWhiteSpace(displayValue) &&
                        displayValue.Equals("Other", StringComparison.InvariantCultureIgnoreCase) &&
                        !string.IsNullOrWhiteSpace(otherValue))
                    {
                        displayValue = $"{otherValue}";
                    }
                }
            }

            if (string.IsNullOrEmpty(displayValue))
                return new HtmlString(string.Empty);

            if (!labelName.EndsWith("?"))
            {
                labelName = $"{labelName}:";
            }

            return new HtmlString($"<div class=\"row py-1\"><div class=\"col-lg-4 col-md-6 fw-bold\">{labelName}</div><div class=\"col-lg-8 col-md-6\">{displayValue}</div></div>");
        }


        public static IHtmlContent GetPainValue(this IHtmlHelper helper, int? painValue, object additionalviewData=null, bool useSpecialChar = true, bool formatInput = true)
        {          

            if (!painValue.HasValue) return new HtmlString(string.Empty);
           var newValue= painValue.ToString();
            switch (painValue.Value)
            {
                case 11:
                    newValue = "Not Tested";
                    break;
                case 12:
                    newValue = "Unable to Test";
                    break;
                default:
                    if (formatInput)
                    {
                        newValue = useSpecialChar ? $"{ painValue }/10" : $"{ painValue } out of 10";
                    }
                    break;
            }
            
            return GetColumnFormat(newValue, additionalviewData);
        }


		/// <summary>
		/// Function replaces line breaks in text with an HTML BR tag
		/// </summary>
		/// <param name="txt">The string to replace line breaks in</param>
		/// <returns>A string with BR s instead of normal line breaks</returns>
		public static IHtmlContent ReplaceLineBreaksForHTMLAndSanitize<TModel, TValue>(
			this IHtmlHelper<TModel> helper,
			Expression<Func<TModel, TValue>> property)
		{
			var value = property.Compile().Invoke(helper.ViewData.Model) as string;
			if (string.IsNullOrEmpty(value))
				return HtmlString.Empty;

			string tempReplace = Formatting.ReplaceLineBreaksForHTML(value);
			tempReplace = Formatting.Sanitize(tempReplace);

			// Return as raw HTML so <br> is rendered
			return new HtmlString(tempReplace);
		}

		/// <summary>
		/// Function replaces line breaks in text with an HTML BR tag
		/// </summary>
		/// <param name="txt">The string to replace line breaks in</param>
		/// <returns>A string with BR s instead of normal line breaks</returns>
		public static IHtmlContent ReplaceLineBreaksForHTML<TModel, TValue>(this IHtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> property, object additionalviewData)
        {
            var value = property.Compile().Invoke(helper.ViewData.Model) as string;
            var expressionProvider = helper.ViewContext.HttpContext.RequestServices.GetService(typeof(ModelExpressionProvider)) as ModelExpressionProvider;
            var name = helper.ViewData.TemplateInfo.GetFullHtmlFieldName(expressionProvider.GetExpressionText(property));
            helper.ViewData[name] = Formatting.ReplaceLineBreaksForHTML(value);
            return helper.DisplayFor(property, additionalviewData);
        }

        /// <summary>
        /// Sanitizes the specified input html string.
        /// This removes all tags and attributes not specified by the white list
        /// </summary>
        /// <param name="input">The input.</param>
        /// <returns></returns>
        public static IHtmlContent Sanitize<TModel, TValue>(this IHtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> property, object additionalviewData)
        {
            var value = property.Compile().Invoke(helper.ViewData.Model) as string;
            var expressionProvider = helper.ViewContext.HttpContext.RequestServices.GetService(typeof(ModelExpressionProvider)) as ModelExpressionProvider;
            var name = helper.ViewData.TemplateInfo.GetFullHtmlFieldName(expressionProvider.GetExpressionText(property));
            helper.ViewData[name] = Formatting.Sanitize(value);
            return helper.DisplayFor(property, additionalviewData);
        }

        /// <summary>
        /// Sanitizes the specified list of input html strings.
        /// This removes all tags and attributes not specified by the white list
        /// </summary>
        /// <param name="input">The input.</param>
        /// <returns></returns>
        public static IHtmlContent SanitizeList<TModel, TValue>(this IHtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> property, object additionalviewData)
        {
            var value = property.Compile().Invoke(helper.ViewData.Model) as List<string>;
            var expressionProvider = helper.ViewContext.HttpContext.RequestServices.GetService(typeof(ModelExpressionProvider)) as ModelExpressionProvider;
            var name = helper.ViewData.TemplateInfo.GetFullHtmlFieldName(expressionProvider.GetExpressionText(property));
            var whitelist = new NSoup.Safety.Whitelist().AddTags("br");
            List<string> sanitizedList = new List<string>();
            foreach (var str in value)
                sanitizedList.Add(NSoupClient.Clean(str, whitelist));

            helper.ViewData[name] = string.Join(", ", sanitizedList);
            return helper.DisplayFor(property, additionalviewData);
        }



        public static IHtmlContent Format24HourDate(this IHtmlHelper htmlHelper, DateTime? date, bool is24hour)
        {
            if(!date.HasValue) return new HtmlString(string.Empty);

            var format = date.Value.ToString(is24hour ? "MM/dd/yyyy HH:mm:ss" : "MM/dd/yyyy h:mm:ss tt");

            return new HtmlString(format);
        }

        public static IHtmlContent GetWillText(this IHtmlHelper helper,bool patientWill, bool caregiverWill, bool clinicianWill)
        {
            if (caregiverWill && clinicianWill && patientWill) return  new HtmlString("Patient, caregiver and clinician ");
            if (caregiverWill && clinicianWill) return new HtmlString("Caregiver and clinician ");
            if (caregiverWill && patientWill) return new HtmlString("Patient and caregiver ");
            if (clinicianWill && patientWill) return new HtmlString("Patient and clinician ");
            if (patientWill) return new HtmlString("Patient ");
            if (caregiverWill) return new HtmlString("Caregiver ");
            if (clinicianWill) return new HtmlString("Clinician ");

            return new HtmlString("");
        }

        public static IHtmlContent Format24HourTime(this IHtmlHelper htmlHelper, DateTime? date, bool is24hour)
        {
            if (!date.HasValue) return new HtmlString(string.Empty);

            var format = date.Value.ToString(is24hour ? "HH:mm" : "h:mm tt");

            return new HtmlString(format);
        }

        public static IHtmlContent FormatOptionListBase(this IHtmlHelper htmlHelper, List<OptionListBaseModel> model)
        {
            if (model == null) new HtmlString(string.Empty);

            var values = new List<string>();
            foreach (OptionListBaseModel option in model)
            {
                values.Add(option.OptionText);
            }

            var position = String.Join(", ", values);
            return new HtmlString(position);

        }

        public static string DisplayYesNo(this IHtmlHelper htmlHelper, bool? fieldValue)
        {
            if (!fieldValue.HasValue)
                return string.Empty;
            return fieldValue.Value ? "Yes" : "No";
        }

        /// <summary>
        /// Displays Yes/No for nullable boolean values using an expression.
        /// Returns empty string if the value is null, "Yes" if true, "No" if false.
        /// </summary>
        public static IHtmlContent DisplayYesNo<TModel, TValue>(this IHtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression) 
            where TModel : BaseDocumentModel
        {
            var fieldValue = expression.Compile().Invoke(helper.ViewData.Model);
            
            if (fieldValue == null)
                return new HtmlString(string.Empty);
                
            if (fieldValue is bool boolValue)
            {
                return new HtmlString($"<span>{(boolValue ? "Yes" : "No")}</span>");
            }
            
            // Handle nullable bool
            var type = fieldValue.GetType();
            if (type == typeof(bool?))
            {
                var nullableBool = fieldValue as bool?;
                if (!nullableBool.HasValue)
                    return new HtmlString(string.Empty);
                return new HtmlString($"<span>{(nullableBool.Value ? "Yes" : "No")}</span>");
            }
            
            return new HtmlString(string.Empty);
        }

        /// <summary>
        /// Displays a field using DisplayFor only if PrintAllQuestions setting is enabled OR the field has a value.
        /// Handles different field types appropriately including booleans, strings, complex objects, and collections.
        /// </summary>
        public static IHtmlContent DisplayForWithPrintAllQuestions<TModel, TValue>(this IHtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression) 
            where TModel : BaseDocumentModel
        {
            var model = helper.ViewData.Model;
            var fieldValue = expression.Compile().Invoke(model);
            
            if (model.ShouldShowField(fieldValue))
            {
                // Pass information to template that this field should be shown even if empty
                return helper.DisplayFor(expression, new { ShowFieldEvenIfEmpty = true });
            }
            
            return new HtmlString(string.Empty);
        }

        /// <summary>
        /// Displays only the field VALUE (no label) in a div wrapper if PrintAllQuestions setting is enabled OR the field has a value.
        /// This method makes it clear that only the value is displayed, wrapped in a standard div.
        /// </summary>
        public static IHtmlContent DisplayValueOnlyWithPrintAllQuestions<TModel, TValue>(this IHtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression) 
            where TModel : BaseDocumentModel
        {
            var model = helper.ViewData.Model;
            var fieldValue = expression.Compile().Invoke(model);
            
            if (model.ShouldShowField(fieldValue))
            {
                return helper.DisplayFor(expression, new { HideLabel = true, ShowFieldEvenIfEmpty = true });
            }
            
            return new HtmlString(string.Empty);
        }

        /// <summary>
        /// Displays only the field VALUE (no label) in a div wrapper if the field has a value.
        /// </summary>
        public static IHtmlContent DisplayValueOnly<TModel, TValue>(this IHtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression) 
            where TModel : BaseDocumentModel
        {
            return helper.DisplayFor(expression, new { HideLabel = true });
        }

        /// <summary>
        /// Displays only the field VALUE (no label) in a span tag if the field has a value.
        /// This method returns just the value wrapped in a span, useful for inline text within existing divs.
        /// Handles nullable types correctly, including integers where 0 is a valid value.
        /// </summary>
        public static IHtmlContent DisplayValueOnlySpan<TModel, TValue>(this IHtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> expression) 
            where TModel : BaseDocumentModel
        {
            var fieldValue = expression.Compile().Invoke(helper.ViewData.Model);
            if(fieldValue == null)
            {
                return new HtmlString(string.Empty);
            }
            else if (fieldValue is string strVal && !string.IsNullOrWhiteSpace(strVal))
            {
                return new HtmlString(Formatting.Sanitize($"<span>{strVal}</span>"));
            }
            else if(fieldValue is int intVal)
            {
                // Handle nullable int, including 0 as a valid value
                return new HtmlString($"<span>{intVal}</span>");
            }
            else if (fieldValue is bool boolVal)
            {
                // Handle boolean values
                return new HtmlString($"<span>{(boolVal ? "Yes" : "No")}</span>");
            }
            else if (fieldValue is DateTime dateTimeVal)
            {
                // Handle DateTime values
                return new HtmlString($"<span>{dateTimeVal.ToString("MM/dd/yyyy")}</span>");
            }
            
            return new HtmlString(string.Empty);
        }
        
        /// <summary>
        /// Displays a string value in a span tag if the value is not null or empty
        /// </summary>
        public static IHtmlContent DisplayValueOnlySpan<TModel>(this IHtmlHelper<TModel> helper, string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                return new HtmlString(Formatting.Sanitize($"<span>{value}</span>"));
            }
            
            return new HtmlString(string.Empty);
        }

        /// <summary>
        /// Helper method to display a value with its unit inline, respecting PrintAllQuestions setting
        /// Shows the value with unit if PrintAllQuestions is enabled OR if the value has data
        /// </summary>
        public static IHtmlContent DisplayValueWithUnit<TModel, TValue, TUnit>(this IHtmlHelper<TModel> helper, Expression<Func<TModel, TValue>> valueExpression, Expression<Func<TModel, TUnit>> unitExpression)
            where TModel : BaseDocumentModel
        {
            var model = helper.ViewData.Model;
            var valueResult = valueExpression.Compile()(model);
            var unitResult = unitExpression.Compile()(model);

            if (!EqualityComparer<TValue>.Default.Equals(valueResult, default) && !string.IsNullOrEmpty(valueResult?.ToString()))
            {
                var valueStr = valueResult.ToString() ?? "";
                var unitStr = unitResult?.ToString() ?? "";
                
                if (!string.IsNullOrEmpty(valueStr) && !string.IsNullOrEmpty(unitStr))
                {
                    return new HtmlString(Formatting.Sanitize($"<span>{valueStr} {unitStr}</span>"));
                }
                else if (!string.IsNullOrEmpty(valueStr))
                {
                    return new HtmlString(Formatting.Sanitize($"<span>{valueStr}</span>"));
                }
            }
            
            return new HtmlString("");
        }

        /// <summary>
        /// Generic helper method to format checkbox-style answers combining multiple boolean fields with their labels
        /// Mimics the legacy CheckboxAnswers behavior for any combination of boolean fields
        /// </summary>
        public static IHtmlContent DisplayCheckboxAnswers<TModel>(this IHtmlHelper<TModel> helper, params object[] values)
            where TModel : BaseDocumentModel
        {
            var model = helper.ViewData.Model;

            // Process pairs of values (boolean condition, string text) using LINQ
            var combinedResult = values
                .Chunk(2) // Group into pairs
                .Where(pair => pair.Length == 2) // Ensure we have complete pairs
                .Where(pair => EvaluateCondition(pair[0], model) && !string.IsNullOrEmpty(pair[1]?.ToString()))
                .Select(pair => pair[1]?.ToString())
                .Where(text => !string.IsNullOrEmpty(text))
                .Aggregate("", (acc, text) => string.IsNullOrEmpty(acc) ? text : $"{acc}, {text}");

            return new HtmlString($"<span>{combinedResult}</span>");
        }

        /// <summary>
        /// Displays checkbox-style answers with a bold label above the answers (multi-line format).
        /// </summary>
        public static IHtmlContent DisplayCheckboxAnswersWithLabel<TModel, TProperty>(this IHtmlHelper<TModel> helper, 
            Expression<Func<TModel, TProperty>> labelExpression, params object[] values)
            where TModel : BaseDocumentModel
        {
            var model = helper.ViewData.Model;
            var labelName = helper.DisplayNameFor(labelExpression).ToString();

            // Process pairs of values (boolean condition, string text) using LINQ
            var combinedResult = values
                .Chunk(2) // Group into pairs
                .Where(pair => pair.Length == 2) // Ensure we have complete pairs
                .Where(pair => EvaluateCondition(pair[0], model) && !string.IsNullOrEmpty(pair[1]?.ToString()))
                .Select(pair => pair[1]?.ToString())
                .Where(text => !string.IsNullOrEmpty(text))
                .Aggregate("", (acc, text) => string.IsNullOrEmpty(acc) ? text : $"{acc}, {text}");
            
            if (string.IsNullOrEmpty(combinedResult))
                return new HtmlString(string.Empty);

            return new HtmlString($"<div><label class=\"font-weight-bold\">{labelName}:</label></div><div>{combinedResult}</div>");
        }

        /// <summary>
        /// Displays checkbox-style answers with a bold label above the answers (multi-line format) - string label overload.
        /// </summary>
        public static IHtmlContent DisplayCheckboxAnswersWithLabel<TModel>(this IHtmlHelper<TModel> helper, 
            string labelText, params object[] values)
            where TModel : BaseDocumentModel
        {
            var model = helper.ViewData.Model;

            // Process pairs of values (boolean condition, string text) using LINQ
            var combinedResult = values
                .Chunk(2) // Group into pairs
                .Where(pair => pair.Length == 2) // Ensure we have complete pairs
                .Where(pair => EvaluateCondition(pair[0], model) && !string.IsNullOrEmpty(pair[1]?.ToString()))
                .Select(pair => pair[1]?.ToString())
                .Where(text => !string.IsNullOrEmpty(text))
                .Aggregate("", (acc, text) => string.IsNullOrEmpty(acc) ? text : $"{acc}, {text}");
            
            if (string.IsNullOrEmpty(combinedResult))
                return new HtmlString(string.Empty);

            return new HtmlString($"<div><span class=\"font-weight-bold\">{labelText}:</span></div><div>{combinedResult}</div>");
        }

        /// <summary>
        /// Displays checkbox-style answers in a Bootstrap row/col structure that only renders if content exists.
        /// </summary>
        public static IHtmlContent DisplayCheckboxAnswersRow<TModel>(this IHtmlHelper<TModel> helper, 
            string labelText, params object[] values)
            where TModel : BaseDocumentModel
        {
            var content = helper.DisplayCheckboxAnswersWithLabel(labelText, values);
            
            // If content is empty, return empty string to avoid rendering wrapper
            if (string.IsNullOrWhiteSpace(content.ToString()))
                return new HtmlString(string.Empty);
                
            return new HtmlString($"<div class=\"row mb-2\"><div class=\"col-12\">{content}</div></div>");
        }

        /// <summary>
        /// Displays checkbox-style answers with a bold label inline (single-line format).
        /// </summary>
        public static IHtmlContent DisplayCheckboxAnswersWithLabelInline<TModel, TProperty>(this IHtmlHelper<TModel> helper, 
            Expression<Func<TModel, TProperty>> labelExpression, params object[] values)
            where TModel : BaseDocumentModel
        {
            var model = helper.ViewData.Model;
            var labelName = helper.DisplayNameFor(labelExpression).ToString();

            // Process pairs of values (boolean condition, string text) using LINQ
            var combinedResult = values
                .Chunk(2) // Group into pairs
                .Where(pair => pair.Length == 2) // Ensure we have complete pairs
                .Where(pair => EvaluateCondition(pair[0], model) && !string.IsNullOrEmpty(pair[1]?.ToString()))
                .Select(pair => pair[1]?.ToString())
                .Where(text => !string.IsNullOrEmpty(text))
                .Aggregate("", (acc, text) => string.IsNullOrEmpty(acc) ? text : $"{acc}, {text}");
            
            if (string.IsNullOrEmpty(combinedResult))
                return new HtmlString(string.Empty);

            return new HtmlString($"<label class=\"font-weight-bold\">{labelName}:</label> {combinedResult}");
        }

        /// <summary>
        /// Helper method to evaluate different types of conditions (bool, Expression, Func)
        /// </summary>
        private static bool EvaluateCondition<TModel>(object condition, TModel model)
        {
            return condition switch
            {
                bool boolValue => boolValue,
                Expression<Func<TModel, bool>> boolExpression => boolExpression.Compile()(model),
                Func<bool> boolFunc => boolFunc(),
                _ => false
            };
        }

        /// <summary>
        /// Displays a value with a hardcoded unit (object overload)
        /// </summary>
        public static IHtmlContent DisplayValueWithHardcodedUnit<TModel>(this IHtmlHelper<TModel> helper, object value, string unit)
            where TModel : BaseDocumentModel
        {
            if (value != null && !string.IsNullOrWhiteSpace(value.ToString()))
            {
                return new HtmlString($"<span>{value} {unit}</span>");
            }
            
            return new HtmlString("");
        }

        /// <summary>
        /// Checks if a table should be displayed based on whether any of the provided values have data
        /// </summary>
        public static bool ShouldDisplayTable<TModel>(this IHtmlHelper<TModel> helper, params object[] values)
            where TModel : BaseDocumentModel
        {
            return values.Any(v => v != null && !string.IsNullOrWhiteSpace(v.ToString()));
        }
        
        /// <summary>
        /// Checks if a measurement table row should be displayed (for tables with Right/Left/Optional third column)
        /// </summary>
        public static bool ShouldDisplayMeasurementRow<TModel>(this IHtmlHelper<TModel> helper, object rightValue, object leftValue, object additionalValue = null)
            where TModel : BaseDocumentModel
        {
            var valuesToCheck = new List<object> { rightValue, leftValue };
            if (additionalValue != null)
            {
                valuesToCheck.Add(additionalValue);
            }
            return valuesToCheck.Any(v => v != null && !string.IsNullOrWhiteSpace(v.ToString()));
        }

        /// <summary>
        /// Displays Yes/No text based on integer or boolean values.
        /// Mimics the GetYesNoText method from the legacy viewer.
        /// For integers: 1 = "Yes", 0 = "No"
        /// For booleans: true = "Yes", false = "No"
        /// </summary>
        public static IHtmlContent DisplayYesNoText<TModel, TValue>(this IHtmlHelper<TModel> helper, 
            Expression<Func<TModel, TValue>> expression)
            where TModel : BaseDocumentModel
        {
            var fieldValue = expression.Compile().Invoke(helper.ViewData.Model);
            
            if (fieldValue != null)
            {
                string response = string.Empty;
                
                // Handle boolean values
                if (fieldValue is bool boolValue)
                {
                    response = boolValue ? "Yes" : "No";
                }
                // Handle integer values
                else if (int.TryParse(fieldValue.ToString(), out int intValue))
                {
                    response = intValue switch
                    {
                        1 => "Yes",
                        0 => "No",
                        _ => string.Empty
                    };
                }
                
                if (!string.IsNullOrEmpty(response))
                {
                    return new HtmlString($"<span>{response}</span>");
                }
            }
            
            return HtmlString.Empty;
        }

        /// <summary>
        /// Displays "Yes/No" followed by comments inline.
        /// Matches legacy behavior where bool field and comments appear on the same line.
        /// Returns empty if both bool value and comments are empty/null.
        /// </summary>
        public static IHtmlContent DisplayYesNoWithComments<TModel>(this IHtmlHelper<TModel> helper, 
            bool? yesNoValue, string comments, string fieldLabel)
        {
            var parts = new List<string>();

            // Add Yes/No part if bool has a value
            if (yesNoValue.HasValue)
            {
                parts.Add(yesNoValue.Value ? "Yes" : "No");
            }

            // Add comments part if not empty
            if (!string.IsNullOrWhiteSpace(comments))
            {
                parts.Add(comments.Trim());
            }

            // Only display if we have content
            if (parts.Any())
            {
                var combinedContent = string.Join(" ", parts);
                return new HtmlString($"<div class=\"pb-1\"><strong>{fieldLabel}:</strong> <span>{combinedContent}</span></div>");
            }

            return HtmlString.Empty;
        }

        public static IHtmlContent DisplayYesNoWithComments<TModel>(this IHtmlHelper<TModel> helper,
            string yesNoValue, string comments, string fieldLabel)
		{
			var parts = new List<string>();

			// Add Yes/No part if bool has a value
			if (yesNoValue.HasValue())
			{
				parts.Add(yesNoValue);
			}

			// Add comments part if not empty
			if (!string.IsNullOrWhiteSpace(comments))
			{
				parts.Add(comments.Trim());
			}

			// Only display if we have content
			if (parts.Any())
			{
				var combinedContent = string.Join(" ", parts);
				return new HtmlString($"<div class=\"pb-1\"><strong>{fieldLabel}:</strong> <span>{combinedContent}</span></div>");
			}

			return HtmlString.Empty;
		}
		/// <summary>
		/// Displays checkbox answers with conditional nested answers (for complex patterns like SelectiveProneToDistractions)
		/// This handles cases where one boolean condition controls whether additional checkbox answers are appended
		/// Displays in 2-column Bootstrap format with label on the left
		/// </summary>
		public static IHtmlContent DisplayCheckboxAnswersWithConditionalSuffix<TModel>(this IHtmlHelper<TModel> helper, 
            string labelName, params object[] values)
            where TModel : BaseDocumentModel
        {
            var model = helper.ViewData.Model;
            var mainAnswers = new List<string>();
            
            // Process all values as pairs of condition/text
            for (int i = 0; i < values.Length; i += 2)
            {
                if (i + 1 < values.Length)
                {
                    var condition = values[i];
                    var text = values[i + 1];
                    
                    // Check if this is a conditional suffix pattern (object array containing condition and nested values)
                    if (text is object[] conditionalPattern && conditionalPattern.Length > 0)
                    {
                        // First element should be the main text
                        if (EvaluateCondition(condition, model) && conditionalPattern[0] is string mainText)
                        {
                            var nestedAnswers = new List<string>();
                            
                            // Process nested checkbox answers (skip the main text at index 0)
                            for (int j = 1; j < conditionalPattern.Length; j += 2)
                            {
                                if (j + 1 < conditionalPattern.Length)
                                {
                                    var nestedCondition = conditionalPattern[j];
                                    var nestedText = conditionalPattern[j + 1];
                                    
                                    if (EvaluateCondition(nestedCondition, model) && !string.IsNullOrEmpty(nestedText?.ToString()))
                                    {
                                        nestedAnswers.Add(nestedText.ToString());
                                    }
                                }
                            }
                            
                            // Add the main text to the list
                            mainAnswers.Add(mainText);
                            
                            // Add each nested answer to the main list (not as a suffix)
                            mainAnswers.AddRange(nestedAnswers);
                        }
                    }
                    else
                    {
                        // Regular checkbox answer pattern
                        if (EvaluateCondition(condition, model) && !string.IsNullOrEmpty(text?.ToString()))
                        {
                            mainAnswers.Add(text.ToString());
                        }
                    }
                }
            }

            if (!mainAnswers.Any())
                return new HtmlString(string.Empty);

            // Join with comma, but use colon after the first item
            var combinedResult = mainAnswers.Count == 1 
                ? mainAnswers[0] 
                : $"{mainAnswers[0]}: {string.Join(", ", mainAnswers.Skip(1))}";
            
            return new HtmlString($@"
                <div class=""row py-1"">
                    <div class=""col-4 fw-bold"">{labelName}:</div>
                    <div class=""col-8"">{combinedResult}</div>
                </div>");
        }

        /// <summary>
        /// Displays checkbox answers in a 2-column Bootstrap format (label | value) using the DisplayAs2ColumnFormat pattern
        /// This is specifically for CognitiveEvaluation which needs the 2-column layout for all fields
        /// </summary>
        public static IHtmlContent DisplayCheckboxAnswersAs2Column<TModel>(this IHtmlHelper<TModel> helper,
            string labelName, params object[] values)
            where TModel : BaseDocumentModel
        {
            var model = helper.ViewData.Model;

            // Process pairs of values (boolean condition, string text) using LINQ
            var combinedResult = values
                .Chunk(2) // Group into pairs
                .Where(pair => pair.Length == 2) // Ensure we have complete pairs
                .Where(pair => EvaluateCondition(pair[0], model) && !string.IsNullOrEmpty(pair[1]?.ToString()))
                .Select(pair => pair[1]?.ToString())
                .Where(text => !string.IsNullOrEmpty(text))
                .Aggregate("", (acc, text) => string.IsNullOrEmpty(acc) ? text : $"{acc}, {text}");

            if (string.IsNullOrEmpty(combinedResult))
                return new HtmlString(string.Empty);

            return new HtmlString($"<div class=\"row py-1\"><div class=\"col-4 fw-bold\">{labelName}:</div><div class=\"col-8\">{combinedResult}</div></div>");
        }

        /// <summary>
        /// Displays a comment field in 2-column Bootstrap format with HTML line breaks
        /// This is specifically for CognitiveEvaluation which needs the 2-column layout for all fields
        /// </summary>
        public static IHtmlContent DisplayCommentAs2Column<TModel, TProperty>(this IHtmlHelper<TModel> helper, 
            Expression<Func<TModel, TProperty>> expression)
            where TModel : BaseDocumentModel
        {
            var func = expression.Compile();
            var value = func(helper.ViewData.Model)?.ToString();
            
            if (string.IsNullOrWhiteSpace(value))
                return new HtmlString(string.Empty);

            var labelName = helper.DisplayNameFor(expression).ToString();
            var formattedContent = Formatting.Sanitize(Formatting.ReplaceLineBreaksForHTML(value));
            
            return new HtmlString($"<div class=\"row py-1\"><div class=\"col-4 fw-bold\">{labelName}:</div><div class=\"col-8\">{formattedContent}</div></div>");
        }

        /// <summary>
        /// Displays a field in traditional definition list format (dt/dd) with bold label above value
        /// Returns nothing if the field has no value - similar to DisplayValueOnlySpan but in dt/dd format
        /// Handles different property types including bool, List&lt;OptionListBaseModel&gt;, and other objects
        /// </summary>
        public static IHtmlContent DisplayAsDefinitionList<TModel, TProperty>(this IHtmlHelper<TModel> helper, 
            Expression<Func<TModel, TProperty>> expression)
            where TModel : BaseDocumentModel
        {
            var model = helper.ViewData.Model;
            var labelName = helper.DisplayNameFor(expression).ToString();
            var func = expression.Compile();
            var value = func(model);

            string displayValue = string.Empty;

            // Handle different property types
            if (value is List<OptionListBaseModel> optionList)
            {
                if (optionList != null && optionList.Any())
                {
                    displayValue = optionList
                        .Where(option => option != null && !string.IsNullOrEmpty(option.OptionText))
                        .Select(option => option.OptionText)
                        .Aggregate("", (acc, text) => string.IsNullOrEmpty(acc) ? text : $"{acc}, {text}");
                }
            }
            else if (value is bool boolValue)
            {
                displayValue = boolValue ? "Yes" : "No";
            }
            else if (value != null)
            {
                displayValue = value.ToString();
            }

            // Return nothing if no value to display
            if (string.IsNullOrWhiteSpace(displayValue))
                return new HtmlString(string.Empty);

            return new HtmlString($"<dt class=\"fw-bold\">{labelName}:</dt><dd>{displayValue}</dd>");
        }

        /// <summary>
        /// Gets the assistant label for treatment documents
        /// </summary>
        public static string GetAssistantLabel<TModel>(this IHtmlHelper<TModel> htmlHelper) 
            where TModel : BaseDocumentModel
        {
            var discipline = htmlHelper.ViewData.Model.Discipline ?? "";
            return $"{discipline}A provided treatment independent of {discipline}";
        }

        /// <summary>
        /// Gets the treatment label for treatment documents
        /// </summary>
        public static string GetTreatmentLabel<TModel>(this IHtmlHelper<TModel> htmlHelper) 
            where TModel : BaseDocumentModel
        {
            var discipline = htmlHelper.ViewData.Model.Discipline ?? "";
            return $"{discipline} treatment";
        }

        /// <summary>
        /// Generates HTML table for CPT4 code treatment data
        /// </summary>
        public static IHtmlContent GetCpt4CodeTableHtml(this IHtmlHelper htmlHelper, TreatmentCpt4CodeGroupModel cpt4CodeGroup)
        {
            if (cpt4CodeGroup?.Cpt4CodeModels == null || cpt4CodeGroup.Cpt4CodeModels.Count == 0)
                return new HtmlString(string.Empty);

            var html = new StringBuilder();
            html.AppendLine("<table class=\"table table-sm table-borderless w-50\">");
            html.AppendLine("<tr><th>Description</th><th style=\"width: 10%; text-align: right;\">Minutes</th></tr>");

            foreach (var item in cpt4CodeGroup.Cpt4CodeModels)
            {
                html.AppendLine("<tr>");
                
                if (!string.IsNullOrWhiteSpace(item.Cpt4Description))
                {
                    html.AppendLine($"<td style=\"width: 90%; text-align: left;\">{item.Cpt4Description}</td>");
                }
                
                if (item.NumberOfMinutes.HasValue)
                {
                    html.AppendLine($"<td style=\"width: 10%; text-align: center;\">{item.NumberOfMinutes}</td>");
                }
                
                html.AppendLine("</tr>");
            }
            
            html.AppendLine("</table>");
            return new HtmlString(html.ToString());
        }


        public static IHtmlContent FormatAddress(this IHtmlHelper htmlHelper, AddressModel address, string label = "Address")
        {
            if (address == null)
                return new HtmlString("");

            var addressContent = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(address.AddressLine1))
                addressContent.Append(address.AddressLine1.Sanitize());

            if (!string.IsNullOrWhiteSpace(address.AddressLine2))
            {
                addressContent.Append("<br/>");
                addressContent.Append(address.AddressLine2.Sanitize());
            }

            if (!string.IsNullOrWhiteSpace(address.City) || !string.IsNullOrWhiteSpace(address.State) || !string.IsNullOrWhiteSpace(address.ZipCode) || !string.IsNullOrWhiteSpace(address.Country))
            {
                addressContent.Append("<br/>");
                addressContent.AppendFormat("{0}, {1} {2} {3}",
                    address.City.Sanitize(),
                    address.State.Sanitize(),
                    address.ZipCode.Sanitize(),
                    address.Country.Sanitize());
            }

            // Only render if we have address data
            if (addressContent.Length > 0)
            {
                if (string.IsNullOrWhiteSpace(label))
                {
                    return new HtmlString($"<div class=\"row py-1\"><div class=\"col-lg-8 col-md-6\">{addressContent}</div></div>");
                }
                return new HtmlString($"<div class=\"row py-1\"><div class=\"col-lg-4 col-md-6 fw-bold\">{label}:</div><div class=\"col-lg-8 col-md-6\">{addressContent}</div></div>");
            }

            return new HtmlString(string.Empty);
        }

        public static IHtmlContent FormatPhoneNumber(this IHtmlHelper htmlHelper, PhoneNumberModel phoneNumber, string label = "Phone")
        {
            if (phoneNumber != null && !string.IsNullOrWhiteSpace(phoneNumber.Number))
            {
                var formattedNumber = $"{phoneNumber.FormattedNumber}";
                //add phone number type if exists
                if (!string.IsNullOrWhiteSpace(phoneNumber.Type))
                {
                    formattedNumber += $" ({phoneNumber.Type.Sanitize()})";
                }
                if (string.IsNullOrWhiteSpace(label))
                {
                    return new HtmlString($"<div class=\"row py-1\"><div class=\"col-lg-8 col-md-8\">{formattedNumber}</div></div>");
                }
                return new HtmlString($"<div class=\"row py-1\"><div class=\"col-12\"><span class=\"fw-bold\">{label}:</span> {formattedNumber}</div></div>");
            }

            return new HtmlString(string.Empty);
        }

    }
}
