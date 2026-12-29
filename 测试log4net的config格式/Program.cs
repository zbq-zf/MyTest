using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace 测试log4net的config格式
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string line = "nihao";

            string line1 = "wohao";

            Console.WriteLine(line); Console.WriteLine(line1); 
            Console.WriteLine("Hello World!");
            Console.WriteLine("Hello World!");
        }
        public class Person
        {
            public string Name { get;set; }
            public string Address { get;set; }
            public string City { get;set; }
            public string Region { get;set; }
            public string PostalCode { get;set; }
            public string Country { get;set; }
        }
        public class XmlSerialization
        {
            public static void SerializePerson(Person person, string filePath)
            {
                XmlSerializer serializer = new XmlSerializer(typeof(Person));
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    serializer.Serialize(writer, person);
                }
            }

            public static Person DeserializePerson(string filePath)
            {
                XmlSerializer serializer = new XmlSerializer(typeof(Person));
                using (StreamReader reader = new StreamReader(filePath))
                {
                    return (Person)serializer.Deserialize(reader);
                }
            }
        }
    }

    // 注意: 生成的代码可能至少需要 .NET Framework 4.5 或 .NET Core/Standard 2.0。
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class configuration
    {

        private configurationConfigSections configSectionsField;

        private configurationLog4net log4netField;

        /// <remarks/>
        public configurationConfigSections configSections
        {
            get
            {
                return this.configSectionsField;
            }
            set
            {
                this.configSectionsField = value;
            }
        }

        /// <remarks/>
        public configurationLog4net log4net
        {
            get
            {
                return this.log4netField;
            }
            set
            {
                this.log4netField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class configurationConfigSections
    {

        private configurationConfigSectionsSection sectionField;

        /// <remarks/>
        public configurationConfigSectionsSection section
        {
            get
            {
                return this.sectionField;
            }
            set
            {
                this.sectionField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class configurationConfigSectionsSection
    {

        private string nameField;

        private string typeField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class configurationLog4net
    {

        private configurationLog4netLogger loggerField;

        private configurationLog4netAppender appenderField;

        /// <remarks/>
        public configurationLog4netLogger logger
        {
            get
            {
                return this.loggerField;
            }
            set
            {
                this.loggerField = value;
            }
        }

        /// <remarks/>
        public configurationLog4netAppender appender
        {
            get
            {
                return this.appenderField;
            }
            set
            {
                this.appenderField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class configurationLog4netLogger
    {

        private configurationLog4netLoggerLevel levelField;

        private configurationLog4netLoggerAppenderref appenderrefField;

        private string nameField;

        /// <remarks/>
        public configurationLog4netLoggerLevel level
        {
            get
            {
                return this.levelField;
            }
            set
            {
                this.levelField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("appender-ref")]
        public configurationLog4netLoggerAppenderref appenderref
        {
            get
            {
                return this.appenderrefField;
            }
            set
            {
                this.appenderrefField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class configurationLog4netLoggerLevel
    {

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class configurationLog4netLoggerAppenderref
    {

        private string refField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string @ref
        {
            get
            {
                return this.refField;
            }
            set
            {
                this.refField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class configurationLog4netAppender
    {

        private configurationLog4netAppenderLockingModel lockingModelField;

        private configurationLog4netAppenderParam[] paramField;

        private configurationLog4netAppenderLayout layoutField;

        private string nameField;

        private string typeField;

        /// <remarks/>
        public configurationLog4netAppenderLockingModel lockingModel
        {
            get
            {
                return this.lockingModelField;
            }
            set
            {
                this.lockingModelField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("param")]
        public configurationLog4netAppenderParam[] param
        {
            get
            {
                return this.paramField;
            }
            set
            {
                this.paramField = value;
            }
        }

        /// <remarks/>
        public configurationLog4netAppenderLayout layout
        {
            get
            {
                return this.layoutField;
            }
            set
            {
                this.layoutField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class configurationLog4netAppenderLockingModel
    {

        private string typeField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class configurationLog4netAppenderParam
    {

        private string nameField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class configurationLog4netAppenderLayout
    {

        private configurationLog4netAppenderLayoutParam paramField;

        private string typeField;

        /// <remarks/>
        public configurationLog4netAppenderLayoutParam param
        {
            get
            {
                return this.paramField;
            }
            set
            {
                this.paramField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class configurationLog4netAppenderLayoutParam
    {

        private string nameField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }


}
