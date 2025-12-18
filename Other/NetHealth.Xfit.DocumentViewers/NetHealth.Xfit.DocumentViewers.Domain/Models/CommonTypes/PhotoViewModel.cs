using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NetHealth.WoundExpert.Collections;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
    /// <summary>
    /// Model for displaying document photos in views
    /// </summary>
    public class PhotoViewModel
    {
        /// <summary>
        /// List of photo keys/identifiers
        /// </summary>
        public List<string> Photos { get; set; }

        /// <summary>
        /// User who uploaded the photos
        /// </summary>
        public PersonModel PhotoUser { get; set; }

        /// <summary>
        /// Date when photos were uploaded
        /// </summary>
        public DateTime PhotoDate { get; set; }

        /// <summary>
        /// Number of photos
        /// </summary>
        public int? PhotoCount { get; set; }

        /// <summary>
        /// Type of photo for determining storage location
        /// </summary>
        public WoundExpertFileType PhotoType { get; set; }

        /// <summary>
        /// Base image URL for constructing photo URLs (deprecated - use ImageService instead)
        /// </summary>
        public string BaseImageUrl { get; set; }

        /// <summary>
        /// Facility ID for photo access
        /// </summary>
        public int FacilityId { get; set; }

        public bool IsPdf { get; set; }

		public PhotoViewModel()
        {
            Photos = new List<string>();
            PhotoUser = new PersonModel();
        }
    }
}
