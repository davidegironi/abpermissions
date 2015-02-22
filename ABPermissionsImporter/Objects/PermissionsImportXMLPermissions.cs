#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Xml.Serialization;

namespace AB.Permissions.Importer.Objects
{
    [Serializable()]
    public class PermissionsImportXMLPermissions
    {
        [XmlElement("Name")]
        public string Name { get; set; }
        [XmlElement("Description")]
        public string Description { get; set; }
    }
}
