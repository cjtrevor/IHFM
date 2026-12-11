using MFiles.VAF.Common;
using MFilesAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IHFM.VAF
{
    public class AgeBackgroundOperations
    {
        public void RefreshResidentAge(Vault vault, Configuration configuration)
        {
            ResidentSearchService residentSearchService = new ResidentSearchService(vault,configuration);
            AgeCalculationService ageCalculationService = new AgeCalculationService();

            List<ObjVerEx> residents = residentSearchService.GetAllResidents();
            residents.ForEach(x => {
                ageCalculationService.RefreshAge(x, configuration);
            });
        }

        /// <summary>
        /// Keeps Age Nok 1..10 current as birthdays pass (and backfills existing residents on the first run).
        /// Only residents where an age actually changes are checked out and in.
        /// </summary>
        public string RefreshNokAges(Vault vault, Configuration configuration)
        {
            ResidentSearchService residentSearchService = new ResidentSearchService(vault, configuration);
            NokAgeService nokAgeService = new NokAgeService(configuration);

            List<ObjVerEx> residents = residentSearchService.GetAllActiveResidents();
            int updated = 0;
            int failed = 0;

            foreach (ObjVerEx resident in residents)
            {
                Dictionary<MFiles.VAF.Configuration.MFIdentifier, int?> changes = nokAgeService.GetNokAgeChanges(resident);
                if (changes.Count == 0)
                    continue;

                bool checkedOut = false;
                try
                {
                    resident.CheckOut();
                    checkedOut = true;

                    nokAgeService.ApplyNokAgeChanges(resident, changes);
                    resident.SaveProperties();
                    resident.CheckIn();
                    updated++;
                }
                catch (Exception e)
                {
                    failed++;
                    SysUtils.ReportErrorToEventLog($"IHFM: RefreshNokAges failed for resident {resident.ID}", e);

                    if (checkedOut)
                    {
                        try { resident.ForceUndoCheckout(); } catch { }
                    }
                }
            }

            return $"Residents checked: {residents.Count}, updated: {updated}, failed: {failed}";
        }

        public void SetAverageSiteAges(Vault vault, Configuration configuration)
        {
            ResidentSearchService residentSearchService = new ResidentSearchService(vault, configuration);
            SiteSearchService siteSearchService = new SiteSearchService(vault,configuration);

            List<ObjVerEx> sites = siteSearchService.GetAllSites();
            List<ObjVerEx> residents = residentSearchService.GetAllActiveResidents();

            foreach (ObjVerEx site in sites)
            {
                int baseSiteID = site.GetLookupID(configuration.BaseSiteID);

                List<ObjVerEx> siteResidents = residents.Where(x => x.GetLookupID(configuration.BaseSiteID) == baseSiteID).ToList();
                int noOfResidents = siteResidents.Count;
                int totalResidentAge = 0;

                foreach (ObjVerEx resident in siteResidents)
                {
                    int age = GetResidentAge(resident, configuration);

                    if(age == -1)
                    {
                        noOfResidents--;
                        continue;
                    }

                    totalResidentAge += age;
                }

                if(noOfResidents > 0)
                {
                    int averageAge = totalResidentAge / noOfResidents;
                    site.SetProperty(configuration.AverageSiteAge, MFDataType.MFDatatypeInteger, averageAge);
                    site.SetProperty(configuration.NumOfResidents, MFDataType.MFDatatypeInteger, noOfResidents);
                    site.SaveProperties();
                }
            }
        }

        private int GetResidentAge(ObjVerEx resident, Configuration configuration)
        {
            string age = resident.GetPropertyText(configuration.Age);
            int ageInt;

            if(!Int32.TryParse(age,out ageInt))
            {
                return -1;
            }

            return ageInt;
        }
    }
}
