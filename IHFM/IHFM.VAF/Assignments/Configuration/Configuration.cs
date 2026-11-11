using MFiles.VAF.Configuration;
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
        [MFClass]
        public MFIdentifier Assignment_Assignment = "{79F7FFC3-6633-4B52-9E67-BCB7638DA379}";
        [MFClass]
        public MFIdentifier Assignment_HeadOffice = "{81543D0C-F897-4A9A-A65C-BCB8F3455E8D}";
        [MFClass]
        public MFIdentifier Assignment_Healthcare = "{25E8A729-4722-45AD-AC83-976FA285BA28}";

        [MFPropertyDef]
        public MFIdentifier Assignment_AssignedTo = "{9BC2CAF4-2936-4B60-8B67-E7E6B935FB32}";
        [MFPropertyDef]
        public MFIdentifier Assignment_Site = "MFiles.Property.Assignmentsite";

        //Property Aliases
        [MFPropertyDef(Required = true)]
        public MFIdentifier SiteCarers = "MFiles.Property.SiteCarers";

        [MFPropertyDef(Required = true)]
        public MFIdentifier SiteIndependantAdministrators = "MFiles.Property.SiteIndependantAdministrators";

        [MFPropertyDef(Required = true)]
        public MFIdentifier SiteAdministrators = "MFiles.Property.SiteAdministrators";

        [MFPropertyDef(Required = true)]
        public MFIdentifier SiteVillageManagers = "MFiles.Property.SiteVillageManagers";

        [MFPropertyDef(Required = true)]
        public MFIdentifier SiteCareManagers = "MFiles.Property.SiteCareManagers";

        [MFPropertyDef(Required = true)]
        public MFIdentifier SiteTeamLeaders = "MFiles.Property.SiteTeamLeaders";

        [MFPropertyDef(Required = true)]
        public MFIdentifier Assignments_Site = "MFiles.Property.BaseSite";

        [MFPropertyDef(Required = true)]
        public MFIdentifier Assignments_NotificationSite = "MFiles.Property.NotificationSite";

        //Admin Configs
        [DataMember]
        [MFClass]
        [JsonConfEditor]
        [ValueOptions(typeof(ClassTypesOptionsProvider))]
        public IEnumerable<MFIdentifier> AssignmentNotificationExclusionClasses { get; set; }
    }
}
