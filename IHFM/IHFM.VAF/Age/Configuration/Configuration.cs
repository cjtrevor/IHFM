using MFiles.VAF.Configuration;
using MFiles.VAF.Extensions.ScheduledExecution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace IHFM.VAF
{
    public partial class Configuration
    {
        //Property Aliases
        [MFPropertyDef(Required = true)]
        public MFIdentifier IDNumber = "MFiles.Property.IDNumber";
        [MFPropertyDef(Required = true)]
        public MFIdentifier Age = "MFiles.Property.Age";
        [MFPropertyDef(Required = true)]
        public MFIdentifier AverageSiteAge = "MFiles.Property.AverageSiteAge";

        //Next of Kin date of birth (source) and age (calculated) pairs.
        //Not required: if an alias is missing in the vault that NOK number is skipped instead of the app failing to start.
        [MFPropertyDef(Required = false)]
        public MFIdentifier DateOfBirth1 = "MFiles.Property.DateOfBirth1";
        [MFPropertyDef(Required = false)]
        public MFIdentifier DateOfBirth2 = "MFiles.Property.DateOfBirth2";
        [MFPropertyDef(Required = false)]
        public MFIdentifier DateOfBirth3 = "MFiles.Property.DateOfBirth3";
        [MFPropertyDef(Required = false)]
        public MFIdentifier DateOfBirth4 = "MFiles.Property.DateOfBirth4";
        [MFPropertyDef(Required = false)]
        public MFIdentifier DateOfBirth5 = "MFiles.Property.DateOfBirth5";
        [MFPropertyDef(Required = false)]
        public MFIdentifier DateOfBirth6 = "MFiles.Property.DateOfBirth6";
        [MFPropertyDef(Required = false)]
        public MFIdentifier DateOfBirth7 = "MFiles.Property.DateOfBirth7";
        [MFPropertyDef(Required = false)]
        public MFIdentifier DateOfBirth8 = "MFiles.Property.DateOfBirth8";
        [MFPropertyDef(Required = false)]
        public MFIdentifier DateOfBirth9 = "MFiles.Property.DateOfBirth9";
        [MFPropertyDef(Required = false)]
        public MFIdentifier DateOfBirth10 = "MFiles.Property.DateOfBirth10";

        [MFPropertyDef(Required = false)]
        public MFIdentifier AgeNok1 = "MFiles.Property.AgeNok1";
        [MFPropertyDef(Required = false)]
        public MFIdentifier AgeNok2 = "MFiles.Property.AgeNok2";
        [MFPropertyDef(Required = false)]
        public MFIdentifier AgeNok3 = "MFiles.Property.AgeNok3";
        [MFPropertyDef(Required = false)]
        public MFIdentifier AgeNok4 = "MFiles.Property.AgeNok4";
        [MFPropertyDef(Required = false)]
        public MFIdentifier AgeNok5 = "MFiles.Property.AgeNok5";
        [MFPropertyDef(Required = false)]
        public MFIdentifier AgeNok6 = "MFiles.Property.AgeNok6";
        [MFPropertyDef(Required = false)]
        public MFIdentifier AgeNok7 = "MFiles.Property.AgeNok7";
        [MFPropertyDef(Required = false)]
        public MFIdentifier AgeNok8 = "MFiles.Property.AgeNok8";
        [MFPropertyDef(Required = false)]
        public MFIdentifier AgeNok9 = "MFiles.Property.AgeNok9";
        [MFPropertyDef(Required = false)]
        public MFIdentifier AgeNok10 = "MFiles.Property.AgeNok10";

        /// <summary>NOK 1..10 as (Date of Birth N, Age Nok N) pairs.</summary>
        public List<Tuple<MFIdentifier, MFIdentifier>> GetNokDateOfBirthAgePairs()
        {
            return new List<Tuple<MFIdentifier, MFIdentifier>>
            {
                Tuple.Create(DateOfBirth1, AgeNok1),
                Tuple.Create(DateOfBirth2, AgeNok2),
                Tuple.Create(DateOfBirth3, AgeNok3),
                Tuple.Create(DateOfBirth4, AgeNok4),
                Tuple.Create(DateOfBirth5, AgeNok5),
                Tuple.Create(DateOfBirth6, AgeNok6),
                Tuple.Create(DateOfBirth7, AgeNok7),
                Tuple.Create(DateOfBirth8, AgeNok8),
                Tuple.Create(DateOfBirth9, AgeNok9),
                Tuple.Create(DateOfBirth10, AgeNok10)
            };
        }

        //Admin Configurations
        [DataMember]
        [JsonConfIntegerEditor(DefaultValue = 60, HelpText = "Interval for refreshing resident ages in hours")]
        public int AgeRunCheckInterval { get; set; }

        [DataMember]
        [JsonConfIntegerEditor(DefaultValue = 30, HelpText = "Interval for refreshing average site ages in hours")]
        public int SiteAverageAgeRunCheckInterval { get; set; }

        [DataMember]
        public Schedule NokAgeRefreshSchedule { get; set; } = new Schedule()
        {
            Enabled = true,
            Triggers = new List<Trigger>()
        };
    }
}
