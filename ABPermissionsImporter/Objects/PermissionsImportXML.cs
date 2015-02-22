#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace AB.Permissions.Importer.Objects
{
    [Serializable()]
    [XmlRoot("root")]
    public class PermissionsImportXML
    {
        [XmlArray("Applications")]
        [XmlArrayItem("Application", typeof(PermissionsImportXMLApplications))]
        public List<PermissionsImportXMLApplications> Applications { get; set; }
    }
}
