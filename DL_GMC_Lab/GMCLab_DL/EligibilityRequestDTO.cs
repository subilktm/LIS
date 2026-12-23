
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for EligibilityDTO
/// </summary>
public class EligibilityRequestDTO
{
    public string cardNumber { get; set; }
    public string emiratesId { get; set; }
    public string clinicianLicense { get; set; }
    public string countryCode { get; set; }
    public bool? isMaternity { get; set; }
    public bool? isPOD { get; set; }
    public string PODId { get; set; }
    public string mobileNumber { get; set; }
    public int? payerId { get; set; }
    public int? serviceCategoryId { get; set; }
    public int? consultationCategoryId { get; set; }
    public int? ultrasoundCategoryId { get; set; }
    public string referralClinicianLicense { get; set; }
    public string referralLetterRefNo { get; set; }
    public bool? isProxyEId { get; set; }
    public bool? isSpecialOlympicsMember { get; set; }
    public string facilityLicense { get; set; }
    public int? serviceSubCategoryId { get; set; }

}