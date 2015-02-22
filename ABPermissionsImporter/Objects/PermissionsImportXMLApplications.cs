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
    public class PermissionsImportXMLApplications
    {
        [XmlElement("Name")]
        public string Name { get; set; }
        [XmlArray("Modules")]
        [XmlArrayItem("Module", typeof(PermissionsImportXMLModules))]
        public List<PermissionsImportXMLModules> Modules { get; set; }
    }
}
