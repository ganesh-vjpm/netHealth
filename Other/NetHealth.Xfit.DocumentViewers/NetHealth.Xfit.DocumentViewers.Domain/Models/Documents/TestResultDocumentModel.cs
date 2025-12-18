
using System;
using System.Collections.Generic;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class TestResultDocumentModel : BaseDocumentModel
    {
        public int? TestResultInstanceID { get; set; }
        public DateTime? OrderDate { get; set; }
        public string Group { get; set; }
        public string Test { get; set; }
        public string FileName { get; set; }

        /// <summary>
        /// Indicates item was received back from the lab. 
        /// </summary>
        public bool? Completed { get; set; }

        /// <summary>
        /// Date the results were received. 
        /// <remarks>
        ///     If a value other than null is saved in this field, Completed will be forced to "true"
        ///     since there is an implicit relationship between completed and the date completed. 
        /// </remarks>
        /// </summary>
        public DateTime? ResultsReceived { get; set; }

        /// <summary>
        /// Comments for the pending orders.  This item may be saved regardless of the completed status. 
        /// </summary>
        public string Comments { get; set; }

        /// <summary>
        /// Gets or sets the observation results.
        /// </summary>
        /// <value>The observation results.</value>
        public string ObservationResults { get; set; }

        /// <summary>
        /// Gets or sets the hi norm value.
        /// </summary>
        /// <value>The hi norm value.</value>
        public float? DefaultHiNorm { get; set; }

        /// <summary>
        /// Gets or sets the default lo norm.
        /// </summary>
        /// <value>The default lo norm.</value>
        public float? DefaultLoNorm { get; set; }


        /// <summary>
        /// Gets or sets the default unit.
        /// </summary>
        /// <value>The default unit.</value>
        public string DefaultUnit { get; set; }

        /// <summary>
        /// Gets or sets the accession number.
        /// </summary>
        /// <value>The accession number.</value>
        public string AccessionNumber { get; set; }

        /// <summary>
        /// Gets or sets the specimen source.
        /// </summary>
        /// <value>The specimen source.</value>
        public string SpecimenSource { get; set; }

        /// <summary>
        /// Gets or sets the specimen source ID.
        /// </summary>
        /// <value>The specimen source ID.</value>
        public int? SpecimenSourceID { get; set; }

        /// <summary>
        /// Gets or sets the specimen source ID.
        /// </summary>
        /// <value>The specimen source ID.</value>
        public int? SpecimenSourceFacilityID { get; set; }

        /// <summary>
        /// Gets or sets the PhysicianOrdersSpecimenSource.
        /// </summary>
        /// <value>The PhysicianOrdersSpecimenSource.</value>
        public bool? PhysicianOrdersSpecimenSource { get; set; }

        /// <summary>
        /// Gets or sets the type of the test.
        /// </summary>
        /// <value>The type of the test.</value>
        public string TestType { get; set; }

        /// <summary>
        /// Gets or sets the testing facility ID.
        /// </summary>
        /// <value>The testing facility ID.</value>
        public int? TestingFacilityID { get; set; }

        /// <summary>
        /// Gets or sets the date of test.
        /// </summary>
        /// <value>The date of test.</value>
        public DateTime? DateOfTest { get; set; }

        /// <summary>
        /// Gets or sets the filler order number
        /// </summary>
        /// <value>The Filler Order Number</value>
        public string FillerOrderNumber { get; set; }

        /// <summary>
        /// Gets or sets the placer order number
        /// </summary>
        /// <value>The Placer Order Number</value>
        public string PlacerOrderNumber { get; set; }

        /// <summary>
        /// Gets or sets the placer group number
        /// </summary>
        /// <value>The Placer Group Number</value>
        public string PlacerGroupNumber { get; set; }

        /// <summary>
        /// Gets or sets the relevant clinical information
        /// </summary>
        /// <value>The Relevant Clinical Information</value>
        public string RelevantClinicalInformation { get; set; }

        /// <summary>
        /// Gets or sets the test result status
        /// </summary>
        /// <value>The Test Result Status</value>
        public string TestResultStatus { get; set; }

        /// <summary>
        /// Gets or sets the test result status ID
        /// </summary>
        /// <value>The Test Result Status ID</value>
        public int? TestResultStatusID { get; set; }

        /// <summary>
        /// Gets or sets the test result specimen action
        /// </summary>
        /// <value>The Test Result Specimen Action</value>
        public string SpecimenAction { get; set; }

        /// <summary>
        /// Gets or sets the test result specimen action ID
        /// </summary>
        /// <value>The Test Result Specimen Action ID</value>
        public int? SpecimenActionID { get; set; }

        /// <summary>
        /// Gets or sets the specimen collection start date
        /// </summary>
        /// <value>The Specimen Collection Start Date</value>
        public DateTime? SpecimenCollectionStartDate { get; set; }

        /// <summary>
        /// Gets or sets the specimen collection end date
        /// </summary>
        /// <value>The Specimen Collection End Date</value>
        public DateTime? SpecimenCollectionEndDate { get; set; }

        /// <summary>
        /// Gets or sets the specimen reject reason
        /// </summary>
        /// <value>The Specimen Reject Reason</value>
        public string SpecimenRejectReason { get; set; }

        /// <summary>
        /// Gets or sets the specimen quality
        /// </summary>
        /// <value>The Specimen Quality</value>
        public string SpecimenQuality { get; set; }

        /// <summary>
        /// Gets or sets the specimen appropriateness
        /// </summary>
        /// <value>The Specimen Appropriateness</value>
        public string SpecimenAppropriateness { get; set; }

        /// <summary>
        /// Gets or sets the specimen condition
        /// </summary>
        /// <value>The Specimen Condition</value>
        public string SpecimenCondition { get; set; }

        /// <summary>
        /// Gets or sets whether or not the result is "read only"
        /// </summary>
        /// <value>Read Only</value>
        public bool? ReadOnly { get; set; }

        /// <summary>
        /// Gets or sets whether or not the result is "reviewed by physician"
        /// </summary>
        /// <value>ResultsReviewedByPhysician</value>
        public bool? ResultsReviewedByPhysician { get; set; }

        /// <summary>
        /// Gets or sets the results.
        /// </summary>
        /// <value>The results.</value>
        public List<TestResultModel> Results { get; set; }
    }

    [Serializable]
    public class TestResultModel
    {
        public int? TestResultInstanceID { get; set; }
        public int? TestResultID { get; set; }
        /// <summary>
        /// Gets or sets the hi norm value.
        /// </summary>
        /// <value>The hi norm value.</value>
        public float? HiNormValue { get; set; }

        /// <summary>
        /// Gets or sets the lo norm value.
        /// </summary>
        /// <value>The lo norm value.</value>
        public float? LoNormValue { get; set; }

        /// <summary>
        /// Gets or sets the result.
        /// </summary>
        /// <value>The result.</value>
        public float? Result { get; set; }

        /// <summary>
        /// Gets or sets the unit.
        /// </summary>
        /// <value>The unit.</value>
        public string Unit { get; set; }

        /// <summary>
        /// Gets or sets the flag.
        /// </summary>
        /// <value>The flag.</value>
        public string Flag { get; set; }

        /// <summary>
        /// Gets or sets the label.
        /// </summary>
        /// <value>The label.</value>
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets the LOINC.
        /// </summary>
        /// <value>The LOINC.</value>
        public string LOINCNUM { get; set; }

        /// <summary>
        /// Gets or sets the PlusMinusResult - if this field has a value, then "Result" should not
        /// </summary>
        /// <value>+1 or -1</value>
        public int? PlusMinusResult { get; set; }

        /// <summary>
        /// Gets or sets the Textual representation of the Result.  This should be used whenever the Result is not a numeric value.
        /// </summary>
        /// <value>The text result</value>
        public string TextResult { get; set; }

        /// <summary>
        /// Gets or sets the Textual representation of the Reference Range (Lo Norm and Hi  Norm).  This should be used whenever the range can't be
        /// parsed into a numeric value for Hi Norm and Lo Norm
        /// </summary>
        /// <value>The text reference range</value>
        public string ReferenceRange { get; set; }

        /// <summary>
        /// Gets or sets the test result status
        /// </summary>
        /// <value>The Test Result Status</value>
        public string TestResultStatus { get; set; }

        /// <summary>
        /// Gets or sets the test result status ID
        /// </summary>
        /// <value>The Test Result Status ID</value>
        public int? TestResultStatusID { get; set; }

        /// <summary>
        /// Gets or sets the Observation Date
        /// </summary>
        /// <value>The Observation Date</value>
        public DateTime? ObservationDate { get; set; }

        /// <summary>
        /// Gets or sets a comment for the result
        /// </summary>
        /// <value>The Result Comment</value>
        public string ResultComment { get; set; }

        /// <summary>
        /// Gets or sets the parent ID for a parent/child result relationship
        /// </summary>
        /// <value>The Parent Test Result ID</value>
        public int? ParentTestResultID { get; set; }

        /// <summary>
        /// Gets or sets the location 
        /// </summary>
        /// <value>Location</value>
        public string Location { get; set; }
    }
}
