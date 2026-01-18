using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Exam1
{
    [XmlRoot("current")]
    public class WeatherResponseXml
    {
        [XmlElement("city")]
        public City City { get; set; }

        [XmlElement("temperature")]
        public Temperature Temperature { get; set; }

        [XmlElement("humidity")]
        public Humidity Humidity { get; set; }

        [XmlElement("pressure")]
        public Pressure Pressure { get; set; }

        [XmlElement("wind")]
        public WindXml Wind { get; set; }

        [XmlElement("clouds")]
        public CloudsXml Clouds { get; set; }

        [XmlElement("visibility")]
        public Visibility Visibility { get; set; }

        [XmlElement("precipitation")]
        public Precipitation Precipitation { get; set; }

        [XmlElement("weather")]
        public WeatherXml Weather { get; set; }

        [XmlElement("lastupdate")]
        public LastUpdate LastUpdate { get; set; }
    }
    public class City
    {
        [XmlAttribute("id")]
        public long Id { get; set; }

        [XmlAttribute("name")]
        public string Name { get; set; }

        [XmlElement("coord")]
        public CoordXml Coord { get; set; }

        [XmlElement("country")]
        public string Country { get; set; }

        [XmlElement("timezone")]
        public int Timezone { get; set; }

        [XmlElement("sun")]
        public Sun Sun { get; set; }
    }

    public class CoordXml
    {
        [XmlAttribute("lon")]
        public double Lon { get; set; }

        [XmlAttribute("lat")]
        public double Lat { get; set; }
    }

    public class Sun
    {
        [XmlAttribute("rise")]
        public string Rise { get; set; }

        [XmlAttribute("set")]
        public string Set { get; set; }
    }

    public class Temperature
    {
        [XmlAttribute("value")]
        public double Value { get; set; }

        [XmlAttribute("min")]
        public double Min { get; set; }

        [XmlAttribute("max")]
        public double Max { get; set; }

        [XmlAttribute("unit")]
        public string Unit { get; set; }
    }

    public class Humidity
    {
        [XmlAttribute("value")]
        public int Value { get; set; }

        [XmlAttribute("unit")]
        public string Unit { get; set; }
    }

    public class Pressure
    {
        [XmlAttribute("value")]
        public int Value { get; set; }

        [XmlAttribute("unit")]
        public string Unit { get; set; }
    }

    public class WindXml
    {
        [XmlElement("speed")]
        public Speed Speed { get; set; }

        [XmlElement("gusts")]
        public Gusts Gusts { get; set; }

        [XmlElement("direction")]
        public Direction Direction { get; set; }
    }

    public class Speed
    {
        [XmlAttribute("value")]
        public double Value { get; set; }

        [XmlAttribute("unit")]
        public string Unit { get; set; }

        [XmlAttribute("name")]
        public string Name { get; set; }
    }

    public class Gusts
    {
        [XmlAttribute("value")]
        public double Value { get; set; }
    }

    public class Direction
    {
        [XmlAttribute("value")]
        public int Value { get; set; }

        [XmlAttribute("code")]
        public string Code { get; set; }

        [XmlAttribute("name")]
        public string Name { get; set; }
    }

    public class CloudsXml
    {
        [XmlAttribute("value")]
        public int Value { get; set; }

        [XmlAttribute("name")]
        public string Name { get; set; }
    }

    public class Visibility
    {
        [XmlAttribute("value")]
        public int Value { get; set; }
    }

    public class Precipitation
    {
        [XmlAttribute("mode")]
        public string Mode { get; set; }
    }

    public class WeatherXml
    {
        [XmlAttribute("number")]
        public int Number { get; set; }

        [XmlAttribute("value")]
        public string Value { get; set; }

        [XmlAttribute("icon")]
        public string Icon { get; set; }
    }

    public class LastUpdate
    {
        [XmlAttribute("value")]
        public string Value { get; set; }
    }
}
