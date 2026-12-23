using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for EligibilityResponseDTO
/// </summary>
public class GetEligibilityResponseDTO
{
    public int? status { get; set; }
    public int? eligibilityId { get; set; }
    public string[] errors { get; set; }
    public GetEligibilityDataDTO data { get; set; }

}
public class GetEligibilityDataDTO
{
    public int ruleId { get; set; }
    public string ruleMessage { get; set; }
    public GetEligibilityCheckDTO eligibilityCheck { get; set; }
}
public class GetEligibilityCheckDTO
{
    public Int64? eligibilityId { get; set; }
    public DateTime? transactionDate { get; set; }
    public string eligibilityIdentifier { get; set; }
    public bool result { get; set; }
    public string mobileNumber { get; set; }
    public string emiratesId { get; set; }
    public string eligibilityStatusId { get; set; }
    public GetEligibilityDenialDTO denial { get; set; }
    public   ClinicianDTO clinician { get; set; }
    public PayerDto payer { get; set; }
}
public class GetEligibilityDenialDTO
{
    public string denialReason { get; set; }
    public string denialCode { get; set; }
}

public class ClinicianDTO
{
    public long clinicianId { get; set; }
    public string licenseNo { get; set; }
}
public class PayerDto
{
    public int payerId { get; set; }
    
}
