using NetHealth.WoundExpert.ExtensionMethods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace NetHealth.Xfit.DocumentViewers.Domain.ClinicalSummaryClasses
{
    public class XMLNameSpaces
    {
        public static XNamespace CCR { get { return XNamespace.Get("urn:astm-org:CCR"); } }
        public static XNamespace HL7 { get { return XNamespace.Get("urn:hl7-org:v3"); } }
    }

    public class DocumentObjectID : ID
    {
        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "CCRDocumentObjectID", this.ToString());
        }
    }

    public class ActorObjectID : ID
    {
        public override string ToString()
        {
            return string.Format("A{0}", base.ToString());
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "ActorObjectID", this.ToString());
        }
    }

    public class ID : XmlSection
    {
        public string Root { get; set; }
        public string Extension { get; set; }

        public override string ToString()
        {
            return string.Format("{0}.{1}", Root, Extension);
        }

        public override XElement ToCCD()
        {
            return new XElement(XMLNameSpaces.HL7 + "id",
              new XAttribute("root", Root),
              new XAttribute("extension", Extension));
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "CCRDataObjectID", this.ToString());
        }
    }

    public class Title
    {
    }

    public class TimePeriod : XmlSection
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public TimePeriod(DateTime startDate, DateTime endDate)
        {
            StartDate = startDate;
            EndDate = endDate;
        }

        public override XElement ToCCD()
        {
            return new XElement("effectiveTime",
              new XElement("low",
                new XAttribute("value", StartDate.ToString("yyyyMMdd"))),
              new XElement("high",
                new XAttribute("value", EndDate.ToString("yyyyMMdd"))));
        }

        public override XElement ToCCR()
        {
            throw new NotImplementedException();
        }
    }

    [XmlType("ClinicalSummaryPerson")]
    public class Person : Actor
    {
        public Name Name { get; set; }
        public BirthDate BirthDate { get; set; }
        public Gender Gender { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Actor",
              this.ID.ToCCR(),
              new XElement(XMLNameSpaces.CCR + "Person",
                this.Name.ToCCR()),
              new XElement(XMLNameSpaces.CCR + "Source",
              new XElement(XMLNameSpaces.CCR + "Actor",
                new XElement(XMLNameSpaces.CCR + "ActorID", this.Source.ID.ToString()))));
        }
    }

    public class Organization : Actor
    {
        public string Name { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Actor",
              this.ID.ToCCR(),
              new XElement(XMLNameSpaces.CCR + "Organization",
                new XElement(XMLNameSpaces.CCR + "Name", Name)),
              new XElement(XMLNameSpaces.CCR + "Source",
                new XElement(XMLNameSpaces.CCR + "Actor",
                  new XElement(XMLNameSpaces.CCR + "ActorID", this.Source.ID.ToString()))));
        }
    }

    public class From : XmlSection
    {
        public Actor Value { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "From",
              new XElement(XMLNameSpaces.CCR + "ActorLink",
                new XElement(XMLNameSpaces.CCR + "ActorID", Value.ID.ToString())));
        }
    }

    public class InformationSystem : Actor
    {
        public string Name { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Actor",
              this.ID.ToCCR(),
              new XElement(XMLNameSpaces.CCR + "InformationSystem",
                new XElement(XMLNameSpaces.CCR + "Name", Name)),
              new XElement(XMLNameSpaces.CCR + "Source",
                new XElement(XMLNameSpaces.CCR + "Actor",
                  new XElement(XMLNameSpaces.CCR + "ActorID", this.Source.ID.ToString()))));

        }
    }

    public class URL : Actor
    {
        public string Value { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            throw new NotImplementedException();
        }
    }

    [XmlInclude(typeof(Person))]
    [XmlInclude(typeof(Organization))]
    [XmlInclude(typeof(InformationSystem))]
    [XmlInclude(typeof(URL))]
    public abstract class Actor : XmlSection
    {
        public ActorObjectID ID { get; set; }
        public List<Address> Addresses { get; set; }
        public List<Communication> Comunications { get; set; }
        public Actor Source { get; set; }
    }

    public class Address : XmlSection
    {
        public string Type { get; set; }
        public string Line1 { get; set; }
        public string Line2 { get; set; }
        public string City { get; set; }
        public string County { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Address",
             Line1.HasValue() ? new XElement(XMLNameSpaces.CCR + "Line1", Line1) : null,
             Line2.HasValue() ? new XElement(XMLNameSpaces.CCR + "Line2", Line2) : null,
             City.HasValue() ? new XElement(XMLNameSpaces.CCR + "City", City) : null,
             County.HasValue() ? new XElement(XMLNameSpaces.CCR + "County", County) : null,
             State.HasValue() ? new XElement(XMLNameSpaces.CCR + "State", State) : null,
             PostalCode.HasValue() ? new XElement(XMLNameSpaces.CCR + "PostalCode", PostalCode) : null,
             Priority.HasValue() ? new XElement(XMLNameSpaces.CCR + "Priority", Priority) : null,
             Status.HasValue() ? new XElement(XMLNameSpaces.CCR + "Status", Status) : null);
        }
    }

    public class Communication : XmlSection
    {
        public string Value { get; set; }
        public string Type { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + Type,
              new XElement(XMLNameSpaces.CCR + "Value", Value));
        }
    }

    public class IDNumber : XmlSection
    {
        public string Value { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "ID", Value);
        }
    }

    [XmlType("ClinicalSummaryPatient")]
    public class Patient : Person
    {
        public List<IDNumber> IDs { get; set; }

        public override XElement ToCCD()
        {
            return new XElement("recordTarget",
              new XElement("patientRole",
                new XElement("id",
                  new XAttribute("extension", this.ID.Extension),
                  new XAttribute("root", this.ID.Root)),
                new XElement("patient",
                  this.Name.ToCCD(),
                  this.Gender != null ? this.Gender.ToCCD() : null,
                  this.BirthDate.ToCCD())));
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Actor",
              this.ID.ToCCR(),
              new XElement(XMLNameSpaces.CCR + "Person",
                this.Name.ToCCR(),
                this.BirthDate != null ? this.BirthDate.ToCCR() : null,
                this.Gender != null ? this.Gender.ToCCR() : null),
              new XElement(XMLNameSpaces.CCR + "IDs",
                  this.IDs.Select(id => id.ToCCR()),
                  new XElement(XMLNameSpaces.CCR + "IssuedBy",
                    new XElement(XMLNameSpaces.CCR + "ActorID", this.Source.ID.ToString())),
                    new XElement(XMLNameSpaces.CCR + "Source")),
              this.Addresses.Select(address => address.ToCCR()),
              this.Comunications.Select(communication => communication.ToCCR()),
              new XElement(XMLNameSpaces.CCR + "Source",
              new XElement(XMLNameSpaces.CCR + "Actor",
                new XElement(XMLNameSpaces.CCR + "ActorID", this.Source.ID.ToString()))));
        }
    }

    public class BirthDate : ExactDateTime
    {
        public BirthDate() { }
        public BirthDate(System.DateTime birthDate) : base(birthDate) { }

        public override XElement ToCCD()
        {
            return new XElement("birthTime",
              new XAttribute("value", this.ToCCDDateFormat()));
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "DateOfBirth",
              new XElement(XMLNameSpaces.CCR + "ExactDateTime",
                base.ToCCRDateFormat()));
        }
    }

    public class ClinicalSummaryDateTime : ExactDateTime
    {
        public ClinicalSummaryDateTime() { }
        public ClinicalSummaryDateTime(System.DateTime dateTime) : base(dateTime) { }

        public override XElement ToCCD()
        {
            return new XElement(XMLNameSpaces.HL7 + "effectiveTime",
              new XAttribute("value", this.ToCCDDateFormat()));
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "DateTime",
              new XElement(XMLNameSpaces.CCR + "ExactDateTime", this.ToCCRDateFormat()));
        }
    }

    public class ExactDateTime : DateTime
    {
        public ExactDateTime() { }
        public ExactDateTime(System.DateTime dateTime) : base(dateTime) { }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "DateTime",
              new XElement(XMLNameSpaces.CCR + "ExactDateTime", this.ToCCRDateFormat()));
        }
    }

    public class ApproximateDateTime : DateTime
    {
        public string Text { get; set; }

        public ApproximateDateTime() { }
        public ApproximateDateTime(System.DateTime dateTime) : base(dateTime) { }
        public ApproximateDateTime(string value) { Text = value; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "DateTime",
              new XElement(XMLNameSpaces.CCR + "ApproximateDateTime",
                new XElement(XMLNameSpaces.CCR + "Text", Text.HasValue() ? Text : this.Value.ToShortDateString())));
        }
    }

    public abstract class DateTime : XmlSection
    {
        public System.DateTime Value { get; set; }

        public DateTime() { }
        public DateTime(System.DateTime Date)
        {
            Value = Date;
        }

        public override string ToString()
        {
            return Value.ToString();
        }

        public string ToString(string format)
        {
            return Value.ToString(format);
        }

        public string ToCCDDateFormat()
        {
            return Value.ToString("yyyyMMddTHHmmsszzz").Replace(":", string.Empty);
        }

        public string ToCCRDateFormat()
        {
            return Value.ToString("yyyy-MM-ddTHH:mm:sszzz");
        }
    }

    public enum Genders
    {
        Male,
        Female
    }

    public class Gender : CodedDescription
    {
        private Genders _Value;
        public Genders Value
        {
            get { return _Value; }
            set
            {
                _Value = value;
                switch (_Value)
                {
                    case Genders.Male:
                        Text = "Male";
                        Code = "M";
                        break;
                    case Genders.Female:
                        Text = "Female";
                        Code = "F";
                        break;
                }
            }
        }

        public Gender() { }
        public Gender(Genders gender) : base("Sex")
        {
            Value = gender;
            System = "2.16.840.1.113883.5.1";
        }

        public override XElement ToCCD()
        {
            return new XElement(XMLNameSpaces.HL7 + "administrativeGenderCode",
              new XAttribute(XMLNameSpaces.HL7 + "code", Code),
              new XAttribute(XMLNameSpaces.HL7 + "codeSystem", System));
        }
    }

    public enum StatusCodes
    {
        Inactive = 0,
        Active = 1,
        //Chronic,
        //Intermittent,
        //Recurrent,
        //RuleOut,
        //RuledOut,
        Resolved = 2
    }

    public class Status : CodedDescription
    {
        private StatusCodes _Value;
        public StatusCodes Value
        {
            get { return _Value; }
            set
            {
                _Value = value;
                switch (_Value)
                {
                    case StatusCodes.Active:
                        Text = "Active";
                        Code = "55561003";
                        break;
                    case StatusCodes.Inactive:
                        Text = "Inactive";
                        Code = "73425007";
                        break;
                    case StatusCodes.Resolved:
                        Text = "Resolved";
                        Code = "413322009";
                        break;
                }
            }
        }

        public Status() { }
        public Status(StatusCodes status) : base("Status")
        {
            Value = status;
            System = "SNOMED CT";
        }
    }

    public class Problem : XmlSection
    {
        public ID ID { get; set; }
        public CodedDescription Description { get; set; }
        public Status Status { get; set; }
        public Actor Source { get; set; }
        public ApproximateDateTime Date { get; set; }

        public override XElement ToCCD()
        {
            return new XElement(XMLNameSpaces.HL7 + "entryRelationship",
              new XAttribute("typeCode", "SUBJ"),
              new XElement(XMLNameSpaces.HL7 + "observation",
                new XAttribute("classCode", "OBS"),
                new XAttribute("moodCode", "EVN"),
                new XElement(XMLNameSpaces.HL7 + "templateId", "2.16.840.1.113883.10.20.1.28"),
                this.ID.ToCCD(),
                this.Description.ToCCD(),
                new XElement(XMLNameSpaces.HL7 + "statusCode",
                  new XAttribute("code", "completed")),
                //this.Onset.ToCCD(),
                this.Source.ToCCD()));
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Problem",
              this.ID.ToCCR(),
              this.Date != null ? this.Date.ToCCR() : null,
              this.Description.ToCCR(),
              this.Status.ToCCR(),
              new XElement(XMLNameSpaces.CCR + "Source",
                new XElement(XMLNameSpaces.CCR + "Actor",
                  new XElement(XMLNameSpaces.CCR + "ActorID", this.Source.ID.ToString()))));
        }
    }

    public class Medication : XmlSection
    {
        public ID ID { get; set; }
        public ApproximateDateTime Date { get; set; }
        public Status Status { get; set; }
        public Actor Source { get; set; }
        public Product Product { get; set; }
        public Directions Directions { get; set; }

        public Medication()
        {
            Status = new Status(StatusCodes.Active);
        }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Medication",
              this.ID.ToCCR(),
              this.Date != null ? this.Date.ToCCR() : null,
              this.Status.ToCCR(),
              new XElement(XMLNameSpaces.CCR + "Source",
                new XElement(XMLNameSpaces.CCR + "Actor",
                  new XElement(XMLNameSpaces.CCR + "ActorID", this.Source.ID.ToString()))),
              this.Product.ToCCR(),
              this.Directions.ToCCR());
        }
    }

    public class Value : XmlSection
    {
        public string Text { get; set; }
        public string Type { get; set; }

        public Value() { }
        public Value(string type)
        {
            Type = type;
        }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + Type,
              new XElement(XMLNameSpaces.CCR + "Value", Text));
        }
    }

    public class Direction : XmlSection
    {
        public Value Dose { get; set; }
        public CodedDescription Route { get; set; }
        public Value Frequency { get; set; }

        public Direction()
        {
            Dose = new Value("Dose");
            Route = new CodedDescription("Route");
            Frequency = new Value("Frequency");
        }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Direction",
              Dose.ToCCR(),
              Route.ToCCR(),
              Frequency.ToCCR());
        }
    }

    public class Directions : Section<Direction>
    {
        public override SectionItemList<Direction> Items { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Directions", Items.ToCCR());
        }
    }


    public class Strength : XmlSection
    {
        public string Value { get; set; }
        public string Unit { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Strength",
              new XElement(XMLNameSpaces.CCR + "Value", Value),
              new XElement(XMLNameSpaces.CCR + "Units",
                new XElement(XMLNameSpaces.CCR + "Unit", Unit)));
        }
    }

    public class Product : XmlSection
    {
        public CodedDescription Name { get; set; }
        public CodedDescription Form { get; set; }
        public Strength Strength { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Product",
              Name.ToCCR(),
              Strength.ToCCR(),
              Form.ToCCR());
        }
    }

    public class Agent : XmlSection
    {
        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            throw new NotImplementedException();
        }
    }

    public class Reaction : XmlSection
    {
        public CodedDescription Description { get; set; }
        //public CodedDescription Severity { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Reaction", this.Description.ToCCR());
        }
    }

    public class Alert : XmlSection
    {
        public ID ID { get; set; }
        public ApproximateDateTime Date { get; set; }
        public CodedDescription Type { get; set; }
        public CodedDescription Description { get; set; }
        public Status Status { get; set; }
        public Actor Source { get; set; }
        public Reaction Reaction { get; set; }

        public Alert()
        {
            Status = new Status(StatusCodes.Active);
        }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Alert",
              this.ID.ToCCR(),
              this.Date != null ? this.Date.ToCCR() : null,
              this.Type.ToCCR(),
              this.Description.ToCCR(),
              this.Status.ToCCR(),
              new XElement(XMLNameSpaces.CCR + "Source",
                new XElement(XMLNameSpaces.CCR + "Actor",
                  new XElement(XMLNameSpaces.CCR + "ActorID", this.Source.ID.ToString()))),
              this.Reaction.ToCCR());
        }
    }

    public class TestResult : XmlSection
    {
        public string Value { get; set; }
        public string Unit { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "TestResult",
              new XElement(XMLNameSpaces.CCR + "Value", this.Value),
              new XElement(XMLNameSpaces.CCR + "Units",
                new XElement(XMLNameSpaces.CCR + "Unit", this.Unit)));
        }
    }

    public class NormalResult : XmlSection
    {
        public string Value { get; set; }
        public string Unit { get; set; }
        public int ValueSequencePosition { get; set; }
        public Actor Source { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Normal",
              new XElement(XMLNameSpaces.CCR + "Value", this.Value),
              new XElement(XMLNameSpaces.CCR + "Units",
                new XElement(XMLNameSpaces.CCR + "Unit", this.Unit)),
              new XElement(XMLNameSpaces.CCR + "ValueSequencePosition", ValueSequencePosition.ToString()),
              new XElement(XMLNameSpaces.CCR + "Source",
                new XElement(XMLNameSpaces.CCR + "Actor",
                  new XElement(XMLNameSpaces.CCR + "ActorID", Source.ID.ToString()))));
        }
    }

    public class Test : XmlSection
    {
        public ID ID { get; set; }
        public CodedDescription Description { get; set; }
        public TestResult TestResult { get; set; }
        public List<NormalResult> NormalResults { get; set; }
        public Actor Source { get; set; }
        public CodedDescription Flag { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Test",
                this.ID.ToCCR(),
                this.Description.ToCCR(),
                new XElement(XMLNameSpaces.CCR + "Source",
                  new XElement(XMLNameSpaces.CCR + "Actor",
                    new XElement(XMLNameSpaces.CCR + "ActorID", Source.ID.ToString()))),
              this.TestResult.ToCCR(),
              new XElement(XMLNameSpaces.CCR + "NormalResult",
                NormalResults.Select(normalResult => new XElement(normalResult.ToCCR()))));
        }
    }

    public class Result : XmlSection
    {
        public ID ID { get; set; }
        public ApproximateDateTime Date { get; set; }
        public CodedDescription Description { get; set; }
        public Actor Source { get; set; }
        public List<Test> Tests { get; set; }

        public Result() { }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Result",
              this.ID.ToCCR(),
              this.Date != null ? this.Date.ToCCR() : null,
              this.Description.ToCCR(),
              new XElement(XMLNameSpaces.CCR + "Source",
                new XElement(XMLNameSpaces.CCR + "Actor",
                  new XElement(XMLNameSpaces.CCR + "ActorID", this.Source.ID.ToString()))),
              this.Tests.Select(test => new XElement(test.ToCCR())));
        }
    }

    public class Problems : Section<Problem>
    {
        public ID ID { get; set; }
        public override SectionItemList<Problem> Items { get; set; }

        public Problems() { }
        //public Problems(string applicationISOCode, ProblemListDocument document, Actor source)
        //{
        //    Items = new SectionItemList<Problem>();
        //    if (document != null)
        //    {
        //        switch (document.Properties.DocumentSettings["ProblemProvider"].ToUpper())
        //        {
        //            case "SNOMED":
        //                foreach (SNOMEDProblem problem in document.Problems)
        //                {
        //                    Items.Add(new Problem()
        //                    {
        //                        ID = new ID() { Root = applicationISOCode, Extension = problem.SNOMED.SNOMEDID },
        //                        Date = problem.ActiveDate.HasValue ? new ApproximateDateTime(problem.ActiveDate.Value) : null,
        //                        Description = new CodedDescription() { Text = problem.SNOMED.Description, Code = problem.SNOMED.SNOMEDCode, System = "SNOMED" },
        //                        Status = new Status((StatusCodes)((int)problem.Status)),
        //                        Source = source ?? new Person()
        //                    });
        //                }
        //                break;
        //            case "ICD":
        //                foreach (ICD9ProblemModel problem in document.Problems)
        //                {
        //                    Items.Add(new Problem()
        //                    {
        //                        ID = new ID() { Root = applicationISOCode, Extension = problem.ICD9.ICD9ID.Value.ToString() },
        //                        Date = problem.ActiveDate.HasValue ? new ApproximateDateTime(problem.ActiveDate.Value) : null,
        //                        Description = new CodedDescription() { Text = problem.ICD9.Description, Code = problem.ICD9.ICD9Code, System = "ICD9-CM" },
        //                        Status = new Status((StatusCodes)((int)problem.Status)),
        //                        Source = source ?? new Person()
        //                    });
        //                }
        //                break;
        //        }
        //    }
        //}

        public override XElement ToCCD()
        {
            return new XElement(XMLNameSpaces.HL7 + "component",
              new XElement(XMLNameSpaces.HL7 + "section",
                new XElement(XMLNameSpaces.HL7 + "templateID",
                  new XAttribute("root", this.ID.ToCCR())),
                new XElement(XMLNameSpaces.HL7 + "code",
                  new XAttribute("code", "11450-4"),
                  new XAttribute("codeSystem", "2.16.840.1.113883.6.1")),
                new XElement(XMLNameSpaces.HL7 + "title", "Problems"),
                //new XElement(XMLNameSpaces.HL7 + "text", this.GetViewModel()),
                new XElement(XMLNameSpaces.HL7 + "entry",
                  new XAttribute("typeCode", "DRIV"),
                  new XElement(XMLNameSpaces.HL7 + "act",
                    new XAttribute("classCode", "ACT"),
                    new XAttribute("moodCode", "EVN"),
                    new XElement(XMLNameSpaces.HL7 + "templateId",
                      new XAttribute("root", "2.16.840.1.113883.10.20.1.27")),
                    this.ID.ToCCD(),
                    new XElement(XMLNameSpaces.HL7 + "code",
                      new XAttribute("nullFlavor", "NA")),
                    this.Items.ToCCD()))));
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Problems", this.Items.ToCCR());
        }
    }

    public class Medications : Section<Medication>
    {
        public override SectionItemList<Medication> Items { get; set; }

        public Medications() { }
        //public Medications(string isoCode, List<NetHealth.WoundExpert.Documents.Medication> activeMedications, Actor source)
        //{
        //    Items = new SectionItemList<Medication>();
        //    foreach (var medication in activeMedications)
        //    {
        //        var direction = new Direction();
        //        direction.Dose.Text = medication.Dosage;
        //        direction.Route.Text = medication.RouteDetail;
        //        direction.Frequency.Text = medication.Time;

        //        Items.Add(new Medication()
        //        {
        //            ID = new ID() { Root = isoCode, Extension = medication.MedicationID.Value.ToString() },
        //            //Date = medication.DateAdded.HasValue ? new ApproximateDateTime(medication.DateAdded.Value) : null,
        //            Date = medication.StartDate.HasValue ? new ApproximateDateTime(medication.StartDate.Value) : new ApproximateDateTime("Not Indicated"),
        //            Status = new Status(StatusCodes.Active),
        //            Product = new Product()
        //            {
        //                Name = new CodedDescription("ProductName")
        //                {
        //                    Text = string.IsNullOrEmpty(medication.BaseMedicationName) ? medication.MedicationName : medication.BaseMedicationName,
        //                    Code = medication.Validated.HasValue && medication.Validated.Value ? medication.GCN_SEQNO.ToString() : string.Empty,
        //                    System = medication.Validated.HasValue && medication.Validated.Value ? "NDDF" : string.Empty
        //                },

        //                Form = new CodedDescription("Form") { Text = medication.DosageFormDetail },
        //                Strength = new Strength() { Value = medication.FullMedicationStrength, Unit = medication.FullMedicationStrengthUOM }
        //            },
        //            Directions = new Directions() { Items = new SectionItemList<Direction>() { direction } },
        //            Source = source ?? new Person()
        //        });
        //    }
        //}

        public override XElement ToCCD()
        {
            return new XElement(XMLNameSpaces.HL7 + "component",
              new XElement(XMLNameSpaces.HL7 + "section",
                new XElement(XMLNameSpaces.HL7 + "templateID",
                  new XAttribute("root", "2.16.840.1.113883.10.20.1.8")),
                new XElement(XMLNameSpaces.HL7 + "code",
                  new XAttribute("code", "10160-0"),
                  new XAttribute("codeSystem", "2.16.840.1.113883.6.1")),
                new XElement(XMLNameSpaces.HL7 + "title", "Medications"),
                this.Items.ToCCD()));
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Medications", this.Items.ToCCR());
        }
    }

    public class Alerts : Section<Alert>
    {
        public override SectionItemList<Alert> Items { get; set; }

        public Alerts() { }
        //public Alerts(string applicationISOCode, List<Allergy> allergies, Actor source)
        //{
        //    Items = new SectionItemList<Alert>();
        //    foreach (var allergy in allergies)
        //    {
        //        var Item = new Alert()
        //        {
        //            ID = new ID() { Root = applicationISOCode, Extension = allergy.AllergyID.Value.ToString() },
        //            Date = allergy.ActiveDate.HasValue ? new ApproximateDateTime(allergy.ActiveDate.Value) : null,
        //            Type = new CodedDescription("Type") { Text = "Drug Allergy", Code = "416098002", System = "SNOMED CT" },
        //            Description = new CodedDescription() { Text = allergy.AllergyDescription },
        //            Reaction = new Reaction() { Description = new CodedDescription() { Text = allergy.Reaction } },
        //            Source = source ?? new Person(),
        //            Status = new Status((StatusCodes)(Convert.ToInt32(allergy.Active)))
        //        };
        //        Items.Add(Item);
        //    }
        //}

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Alerts", this.Items.ToCCR());
        }
    }

    public class Results : Section<Result>
    {
        public override SectionItemList<Result> Items { get; set; }

        public Results() { }
        //public Results(string applicationISOCode, List<PendingOrderTO> pendingOrders, Actor source)
        //{
        //    Items = new SectionItemList<Result>();
        //    if (pendingOrders != null)
        //    {
        //        foreach (var result in pendingOrders)
        //        {
        //            var Item = new Result()
        //            {
        //                ID = new ID() { Root = applicationISOCode, Extension = result.AncillaryServiceOrderID.Value.ToString() },
        //                Date = result.DateOfTest.HasValue() ? new ApproximateDateTime(result.DateOfTest) : null,
        //                Description = new CodedDescription() { Text = result.AncillaryServiceTitle, Code = result.LoincCode.Trim(), System = "LOINC" },
        //                Tests = result.Results.Select(test =>
        //                  new Test()
        //                  {
        //                      ID = new ID() { Root = applicationISOCode, Extension = test.AncillaryServiceOrdersResultsID.Value.ToString() },
        //                      //Description = new CodedDescription() { Text = test.Label },
        //                      //Description = new CodedDescription() { Text = result.AncillaryServiceTitle, Code = result.LoincCode.Trim(), System = "LOINC" }, 
        //                      Description = new CodedDescription() { Text = test.Label, Code = test.LOINCNUM, System = "LOINC" },
        //                      TestResult = new TestResult()
        //                      {
        //                          Value = test.FormattedResult,
        //                          Unit = test.Unit
        //                      },
        //                      Source = source ?? new Person(),
        //                      NormalResults = new List<NormalResult>()
        //                    {
        //          new NormalResult()
        //          {
        //            Value = test.LoNormValue.HasValue ? test.LoNormValue.Value.ToString() : string.Empty,
        //            Unit = test.Unit,
        //            ValueSequencePosition = 1,
        //            Source = source ?? new Person()
        //          },
        //          new NormalResult()
        //          {
        //             Value = test.HiNormValue.HasValue ? test.HiNormValue.Value.ToString() : string.Empty,
        //             Unit = test.Unit,
        //             ValueSequencePosition = 2,
        //             Source = source ?? new Person()
        //          }
        //                    },
        //                      Flag = new CodedDescription("Flag") { Text = test.Flag }
        //                  }).ToList(),
        //                Source = source ?? new Person()
        //            };
        //            Items.Add(Item);
        //        }
        //    }
        //}

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Results", this.Items.ToCCR());
        }
    }

    public class CodedDescription : XmlSection
    {
        public string Text { get; set; }
        public string Code { get; set; }
        public string System { get; set; }
        public string Type { get; set; }

        public CodedDescription()
        {
            Type = "Description";
        }
        public CodedDescription(string type)
        {
            Type = type;
        }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + Type,
              new XElement(XMLNameSpaces.CCR + "Text", Text),
              new XElement(XMLNameSpaces.CCR + "Code",
                new XElement(XMLNameSpaces.CCR + "Value", Code),
                new XElement(XMLNameSpaces.CCR + "CodingSystem", System)));
        }
    }

    public class Purpose : XmlSection
    {
        public ExactDateTime DateTime { get; set; }
        public CodedDescription Description { get; set; }

        public override XElement ToCCD()
        {
            throw new NotImplementedException();
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Purpose",
              DateTime.ToCCR(),
              Description.ToCCR());
        }
    }

    public abstract class Section<T> : XmlSection
      where T : XmlSection
    {
        public abstract SectionItemList<T> Items { get; set; }

        public abstract override XElement ToCCD();

        public abstract override XElement ToCCR();
    }

    public class Name : XmlSection
    {
        public string Given { get; set; }
        public string Family { get; set; }

        public override string ToString()
        {
            return string.Format("{0} {1}", Given, Family);
        }

        public override XElement ToCCD()
        {
            return new XElement(XMLNameSpaces.CCR + "name",
              new XElement(XMLNameSpaces.CCR + "given", Given),
              new XElement(XMLNameSpaces.CCR + "family", Family));
        }

        public override XElement ToCCR()
        {
            return new XElement(XMLNameSpaces.CCR + "Name",
              new XElement(XMLNameSpaces.CCR + "CurrentName",
                new XElement(XMLNameSpaces.CCR + "Given", Given),
                new XElement(XMLNameSpaces.CCR + "Family", Family)));
        }
    }

    public class SectionItemList<T> : List<T>
      where T : XmlSection
    {
        public XElement[] ToCCD()
        {
            return this.Select(item => item.ToCCD()).ToArray();
        }

        public XElement[] ToCCR()
        {
            return this.Select(item => item.ToCCR()).ToArray();
        }
    }

    public abstract class XmlSection
    {
        public abstract XElement ToCCD();
        public abstract XElement ToCCR();
    }
}
