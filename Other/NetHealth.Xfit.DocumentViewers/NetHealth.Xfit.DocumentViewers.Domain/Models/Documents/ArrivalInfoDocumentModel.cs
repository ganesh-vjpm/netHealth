

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NetHealth.Xfit.DocumentViewers.Domain
{

    public class ArrivalInfoDocumentModel : BaseDocumentModel
    {
        public int? ArrivalInfoInstanceID { get; set; }


        [Display(Name = "Signs or symptoms of abuse/neglect since last visit?")]
        // TODO: ReplaceLineBreaksForHTML() and sanitize()
        public string AbuseNeglect { get; set; }

        public int? AbuseNeglectCode { get; set; }


        [Display(Name = "Accompanied By")]
        public string ArrivalAccompaniedBy { get; set; }


        public string ArrivalCondition { get; set; }

        public int? ArrivalConditionCode { get; set; }


        [Display(Name = "Ambulatory Status")]
        public string ArrivalStatus { get; set; }

        public int? ArrivalStatusCode { get; set; }

        [Display(Name = "Any new allergies or adverse reactions")]
        public string ChangesAllergies { get; set; }

        public int? ChangesAllergiesCode { get; set; }


        [Display(Name = "Experienced change in activities of daily living that may affect risk of falls")]
        public string ChangesFall { get; set; }

        public int? ChangesFallCode { get; set; }


        [Display(Name = "Experienced any changes in pain level or management")]
        public string ChangesPain { get; set; }

        public int? ChangesPainCode { get; set; }

        public int? Cleanliness { get; set; }


        public string CognitiveStatus { get; set; }


        [Display(Name = "Secondary Verification Process Completed")]
        public string FPVPCompleted { get; set; }

        public int? FPVPCompletedCode { get; set; }

        [Display(Name = "")]
        public int? FollowCarePlan { get; set; }

        [Display(Name = "")]
        public string FollowCarePlanComments { get; set; }

        [Display(Name = "")]
        public int? Grooming { get; set; }


        public string IsolationPrecautions {
            get {
                var list = new List<string>();
                if (IsolationMRSA) {
                    list.Add("MRSA");
                }
                if (IsolationCDiff) {
                    list.Add("CDiff");
                }
                if (IsolationVRE) {
                    list.Add("VRE");
                }
                if (IsolationOther) {
                    var other = "Other";
                    if (IsolationOtherNotes != string.Empty) {
                        other += " (" + IsolationOtherNotes + ")";
                    }
                    list.Add(other);
                }
                return list.Count > 0 ? string.Join(", ", list) : null;
            }
            //set {
            //    IsolationPrecautions = value;
            //}
        }

        public bool IsolationCDiff { get; set; }

        public bool IsolationMRSA { get; set; }

        public bool IsolationOther { get; set; }

        public string IsolationOtherNotes { get; set; }

        public bool IsolationVRE { get; set; }

        public bool IsolationAirborne { get; set; }

        public string IsolationAirborneNotes { get; set; }

        public bool IsolationDroplet { get; set; }

        public string IsolationDropletNotes { get; set; }

        public bool IsolationContact { get; set; }

        public string IsolationContactNotes { get; set; }


        [Display(Name = "Added or deleted any medications")]
        // TODO: no label, custom text
        public string MedicationChanges { get; set; }

        public int? MedicationChangesCode { get; set; }


        [Display(Name = "Medication list received, reviewed and entered")]
        public bool MedicationListReceived { get; set; }


        [Display(Name = "Comments")]
        public string MedicationChangesComments { get; set; }

        public string OtherNotes { get; set; }


        [Display(Name = "Patient Identification Verified")]
        public string PIVerified { get; set; }

        [Display(Name = "Patient identity verified")]
        public int? PIVerifiedCode { get; set; }


        [Display(Name = "Patient is in Isolation Precaution?")]
        public string PatientOnIsolation { get; set; }

        public int? PatientOnIsolationCode { get; set; }

        public int? PatientOrientation { get; set; }


        [Display(Name = "Is patient oriented to person, place, and time?")]
        public string PatientOriented { get; set; }

        public int? PatientOrientedCode { get; set; }

        [Display(Name = "")]
        public int? PhysicianVisits { get; set; }

        [Display(Name = "")]
        public string PhysicianVisitsComments { get; set; }

        public int? PrimaryCareGiver { get; set; }

        public string PrimaryCareGiverName { get; set; }


        [Display(Name = "Added any significant procedures or medical diagnosis")]
        public string ProcsIllness { get; set; }

        public int? ProcsIllnessCode { get; set; }


        [Display(Name = "Comments")]
        public string ProcsIllnessComments { get; set; }


        [Display(Name = "All ordered tests and consults were completed")]
        public string TestsDone { get; set; }

        public int? TestsDoneCode { get; set; }


        [Display(Name = "Comments")]
        public string TestsDoneComments { get; set; }

        public int? TypeOfVisit { get; set; }


        [Display(Name = "Reason for today's visit")]
        public string VisitReason { get; set; }

        public string TransferAssistance { get; set; }

        public int? TransferAssistanceCode { get; set; }

        public string HospitalizedSinceLastVisit { get; set; }

        public int? HospitalizedSinceLastVisitCode { get; set; }

        public string DressingInPlace { get; set; }

        public int? DressingInPlaceCode { get; set; }

        public string CompressionInPlace { get; set; }

        public int? CompressionInPlaceCode { get; set; }

        public string OffloadingInPlace { get; set; }

        public int? OffloadingInPlaceCode { get; set; }


        [Display(Name = "Is the patient taking a blood thinner medication or at risk for increased bleeding?")]
        public string BloodThinner { get; set; }

        public int? BloodThinnerCode { get; set; }


        [Display(Name = "Blood Thinner Comments ")]
        public string BloodThinnerNotes { get; set; }


        [Display(Name = "Subjective")]
        // TODO: ReplaceLineBreaksForHTML() and sanitize()
        public string Subjective { get; set; }

        [Display(Name = "Pain In")]
        public int? PainLevelIn { get; set; }

        [Display(Name = "Pain Out")]
        public int? PainLevelOut { get; set; }

        // TODO: no label, custom text
        public bool? AbuseNeglectIndication { get; set; }

        public string MeansOfArrival { get; set; }

        public int? MeansOfArrivalCode { get; set; }


        [Display(Name = "Other Means of Arrival")]
        public string MeansOfArrivalOther { get; set; }


        [Display(Name = "Has this patient’s primary residence been within a long-term care facility for greater than 90 consecutive days?")]
        public string LTCOver90Days { get; set; }

        public int? LTCOver90DaysCode { get; set; }

        public bool ShowMedicationsSection =>
            MedicationListReceived || !string.IsNullOrWhiteSpace(MedicationChanges);
    

        public ArrivalInfoDocumentModel():base()
        { HideDetailsLabel = true; }
    }
}
