using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for EligibilityResponseDTO
/// </summary>
public class PostEligibilityResponseDTO
{
    public int? status { get; set; }
    public int? eligibilityId { get; set; }
    public string[] errors { get; set; }

    public string message { get; set; }
    public EligibilityDataDTO data { get; set; }

}
public class EligibilityDataDTO
{
    public int ruleId { get; set; }
    public string ruleMessage { get; set; }
    public Int64? eligibilityId { get; set; }
}
public class CancelEligibilityResponseDTO
{
    public int? status { get; set; }
    public string[] errors { get; set; }

    public List<string> data { get; set; }

}
