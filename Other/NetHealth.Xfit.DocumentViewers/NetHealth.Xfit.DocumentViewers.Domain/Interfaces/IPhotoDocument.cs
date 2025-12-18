using System;
using System.Collections.Generic;
using NetHealth.WoundExpert.Collections;

namespace NetHealth.Xfit.DocumentViewers.Domain.Interfaces
{
	/// <summary>
	/// Interface for document models that contain photo properties
	/// </summary>
	public interface IPhotoDocument
	{
		/// <summary>
		/// List of photo identifiers/keys
		/// </summary>
		List<string> Photos { get; }

		/// <summary>
		/// User who uploaded the photos
		/// </summary>
		PersonModel PhotoUser { get; }

		/// <summary>
		/// Date when photos were uploaded
		/// </summary>
		DateTime PhotoDate { get; }

		/// <summary>
		/// Type of photo for determining storage location
		/// </summary>
		WoundExpertFileType PhotoType { get; }

		/// <summary>
		/// Number of photos (optional)
		/// </summary>
		int? PhotoCount { get; }

		bool IsPdf { get; }
	}
}
