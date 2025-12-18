
using NetHealth.WoundExpert.ExtensionMethods;
using System;


namespace NetHealth.Xfit.DocumentViewers.Domain
{
   
    public class EntityDocumentModel : BaseDocumentModel
    {
        /// <summary>
        /// The type of Entity
        /// </summary>
        public string EntityType { get; set; }
        /// <summary>
        /// The Entity number
        /// </summary>
        public string EntityNumber { get; set; }
        /// <summary>
        /// The full Location Description of the Entity
        /// </summary>
        public string EntityLocationDescription { get; set; }
        /// <summary>
        /// Full location of the entity
        /// </summary>    
        public string EntityLocation
        {
            get
            {
                if (!this.EntityType.HasValue() && !this.EntityNumber.HasValue() && !this.EntityLocationDescription.HasValue())
                    return "";
                else
                    return this.EntityType + " #" + this.EntityNumber + " " + this.EntityLocationDescription;
            }
        }

        /// <summary>
        /// The description of the EntityType. Needed for ProgressNote
        /// </summary> 
        public string EntityTypeDescription { get; set; }

        #region Constructor

        public EntityDocumentModel()
        {
            EntityType = String.Empty;
            EntityNumber = String.Empty;
            EntityLocationDescription = String.Empty;
            EntityTypeDescription = String.Empty;
        }

        #endregion
    }
}