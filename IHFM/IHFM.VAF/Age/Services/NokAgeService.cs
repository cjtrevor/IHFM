using MFiles.VAF.Common;
using MFiles.VAF.Configuration;
using MFilesAPI;
using System;
using System.Collections.Generic;

namespace IHFM.VAF
{
    /// <summary>
    /// Calculates Age Nok 1..10 on a resident from Date of Birth 1..10.
    /// The age property is only added to the object when the matching date of birth has a value,
    /// and removed again when the date of birth is cleared.
    /// </summary>
    public class NokAgeService
    {
        private readonly Configuration _configuration;

        public NokAgeService(Configuration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Works out which Age Nok properties need to change. Key = age property, value = new age (null = remove).
        /// Does not modify the object.
        /// </summary>
        public Dictionary<MFIdentifier, int?> GetNokAgeChanges(ObjVerEx resident)
        {
            Dictionary<MFIdentifier, int?> changes = new Dictionary<MFIdentifier, int?>();

            foreach (Tuple<MFIdentifier, MFIdentifier> pair in _configuration.GetNokDateOfBirthAgePairs())
            {
                MFIdentifier dateOfBirth = pair.Item1;
                MFIdentifier ageNok = pair.Item2;

                if (!dateOfBirth.IsResolved || !ageNok.IsResolved)
                    continue;

                int? newAge = resident.HasValue(dateOfBirth)
                    ? CalculateAge(Convert.ToDateTime(resident.GetProperty(dateOfBirth).TypedValue.Value))
                    : null;

                if (newAge.HasValue)
                {
                    int? currentAge = resident.HasValue(ageNok)
                        ? Convert.ToInt32(resident.GetProperty(ageNok).TypedValue.Value)
                        : (int?)null;

                    if (currentAge != newAge)
                        changes.Add(ageNok, newAge);
                }
                else if (resident.HasProperty(ageNok))
                {
                    changes.Add(ageNok, null);
                }
            }

            return changes;
        }

        /// <summary>
        /// Applies the changes to the object's properties. Returns true if anything changed (caller saves).
        /// </summary>
        public bool ApplyNokAgeChanges(ObjVerEx resident, Dictionary<MFIdentifier, int?> changes)
        {
            foreach (KeyValuePair<MFIdentifier, int?> change in changes)
            {
                if (change.Value.HasValue)
                    resident.SetProperty(change.Key, MFDataType.MFDatatypeInteger, change.Value.Value);
                else
                    resident.RemoveProperty(change.Key);
            }

            return changes.Count > 0;
        }

        /// <summary>
        /// For use inside resident event handlers (object already checked out).
        /// </summary>
        public void SetNokAges(ObjVerEx resident)
        {
            if (ApplyNokAgeChanges(resident, GetNokAgeChanges(resident)))
                resident.SaveProperties();
        }

        /// <summary>
        /// Age in completed years. Null when the date of birth is in the future.
        /// </summary>
        public static int? CalculateAge(DateTime dateOfBirth)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - dateOfBirth.Year;

            if (dateOfBirth.Date > today.AddYears(-age))
                age--;

            return age < 0 ? (int?)null : age;
        }
    }
}
