using IHFM.VAF.Email.Services;
using MFiles.VAF.Common;
using MFilesAPI;
using System;

namespace IHFM.VAF
{
    public partial class VaultApplication
    {
        /// <summary>
        /// Emails the staff member in "Assign To:" when an Enquiry is created (same mechanism as Chevrah Shift Allocation).
        /// Body is a placeholder for now: just the enquiry object ID.
        /// A mail failure is logged to the event log and does not block the enquiry being created.
        /// </summary>
        // DISABLED until the client's SMTP details are configured. Uncomment to switch the email on.
        //[EventHandler(MFEventHandlerType.MFEventHandlerAfterCreateNewObjectFinalize, Class = "MFiles.Class.Enquiry")]
        public void Enquiry_AfterCreateNewObjectFinalize(EventHandlerEnvironment env)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Configuration.Email_SMTP)
                    || !Configuration.Enquiry_AssignTo.IsResolved
                    || !Configuration.Staff_EmailAddress.IsResolved)
                    return;

                if (!env.ObjVerEx.HasValue(Configuration.Enquiry_AssignTo))
                    return;

                Lookup staffLookup = env.ObjVerEx.GetProperty(Configuration.Enquiry_AssignTo).TypedValue.GetValueAsLookup();
                if (staffLookup == null || staffLookup.Deleted)
                    return;

                var staffObjVer = new ObjVerEx(env.Vault, staffLookup);
                string emailAddress = staffObjVer.GetPropertyText(Configuration.Staff_EmailAddress);
                if (string.IsNullOrWhiteSpace(emailAddress))
                    return;

                EmailService emailService = new EmailService(Configuration);
                emailService.SendSimpleEmail(emailAddress.Trim(), "New Enquiry", $"Enquiry {env.ObjVer.ID}");
            }
            catch (Exception ex)
            {
                SysUtils.ReportErrorToEventLog($"IHFM: Enquiry {env.ObjVer.ID} assignment email failed", ex);
            }
        }
    }
}
