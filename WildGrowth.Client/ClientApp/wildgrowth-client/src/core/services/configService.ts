import BossModel from '../models/config/BossModel.ts';
import ClassModel from '../models/config/ClassModel.ts';

// TODO : replace with api calls

const getClasses = () => {
  return firstLetterToLowerCase(JSON.parse(`[
    {
      "Name": "Berserker",
      "Group": "Warriors",
      "Role": "DamageDealer",
      "Type": "BerserkerClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1QpdFMV-y0tEyxg4GlDxwKprD9li3sgEV3fnSyH_kCqk/edit"
        }
      ]
    },
    {
      "Name": "Destroyer",
      "Group": "Warriors",
      "Role": "DamageDealer",
      "Type": "DestroyerClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1lh3uX7-3n6rI7uiMFk032dot1fAIu5DVxQKz99X9vX0/edit"
        }
      ]
    },
    {
      "Name": "Gunlancer",
      "Group": "Warriors",
      "Role": "DamageDealer",
      "Type": "GunlancerClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1EPVvtqL_5URvU6H6RP89pWi_0qmo7RJJAsqA4rGuGac/edit"
        }
      ]
    },
    {
      "Name": "Paladin",
      "Group": "Warriors",
      "Role": "Support",
      "Type": "PaladinClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/13q48wuWMMJ8bTJHf1ro_xOECS_OOzaEv0y47msJxt4g/edit"
        }
      ]
    },
    {
      "Name": "Slayer",
      "Group": "Warriors",
      "Role": "DamageDealer",
      "Type": "SlayerClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1hZuP7TRwvaNDBnt7QKZJB-TdJLKvgtRdxhQr104l5Qg/edit"
        }
      ]
    },
    {
      "Name": "Arcanist",
      "Group": "Mages",
      "Role": "DamageDealer",
      "Type": "ArcanistClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1MWWgdrTIJBj0WXmAqE4DspVobgMlDx4aaI7ZwCj1-AM/edit"
        }
      ]
    },
    {
      "Name": "Bard",
      "Group": "Mages",
      "Role": "Support",
      "Type": "BardClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1hgR9_xMPaB95NUPgEx0hwgE9vjAQQCeVK6S74ZDnR58/edit"
        }
      ]
    },
    {
      "Name": "Sorceress",
      "Group": "Mages",
      "Role": "DamageDealer",
      "Type": "SorceressClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1Nmia4tXicFJb6aiErXfFDeRSI9NAthvU23A8d038_m4/edit"
        }
      ]
    },
    {
      "Name": "Summoner",
      "Group": "Mages",
      "Role": "DamageDealer",
      "Type": "SummonerClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/13a6tgsxCBJNXvTpaW86AvtpK4BA6Z4c7OFLxG5ymA5s/edit"
        }
      ]
    },
    {
      "Name": "Glaivier",
      "Group": "Fighters",
      "Role": "DamageDealer",
      "Type": "GlaivierClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1X6zj1AJBUiYpADNKCIaeJsQYT1IZc8V_2YeXFz-KuYc/edit"
        }
      ]
    },
    {
      "Name": "Scrapper",
      "Group": "Fighters",
      "Role": "DamageDealer",
      "Type": "ScrapperClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1AQ300Di03divMVbRimnp0LmFN7VBQMSBqQaXZP2sDEo/edit"
        }
      ]
    },
    {
      "Name": "Soulfist",
      "Group": "Fighters",
      "Role": "DamageDealer",
      "Type": "SoulfistClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/12IcR8HrywQQhhThnGZxz-Gsq4KryrT5aKggGcgkX9bA/edit"
        }
      ]
    },
    {
      "Name": "Wardancer",
      "Group": "Fighters",
      "Role": "DamageDealer",
      "Type": "WardancerClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1EQD2Rt7XTDBDJMMz2zFK9Swcc1io4ycbicbEwauUaFg/edit"
        }
      ]
    },
    {
      "Name": "Striker",
      "Group": "Fighters",
      "Role": "DamageDealer",
      "Type": "StrikerClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1jwN-92AAbPhXSEeUcD_92Gj10KVJKnex7qq77V-wsG0/edit"
        }
      ]
    },
    {
      "Name": "Breaker",
      "Group": "Fighters",
      "Role": "DamageDealer",
      "Type": "BreakerClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1OJQfnS3yd8sxNLI8gpxmrzW5fLoTt0Rl8AuP2adw9RU/edit"
        }
      ]
    },
    {
      "Name": "Artillerist",
      "Group": "Gunners",
      "Role": "DamageDealer",
      "Type": "ArtilleristClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1tCijlx-0S31CBUS_at69RBtzYwu-2rMfXT2A6TbJzh8/edit"
        }
      ]
    },
    {
      "Name": "Deadeye",
      "Group": "Gunners",
      "Role": "DamageDealer",
      "Type": "DeadeyeClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/11UgBa19HP7-BZv09tNJTBTIbvx7oQvSWFcBsGGIUXd8/edit"
        }
      ]
    },
    {
      "Name": "Gunslinger",
      "Group": "Gunners",
      "Role": "DamageDealer",
      "Type": "GunslingerClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1Dr4egW6_YR7JGkukK-pbPXg3ckbfE31iuMxOSSudD64/edit"
        }
      ]
    },
    {
      "Name": "Machinist",
      "Group": "Gunners",
      "Role": "DamageDealer",
      "Type": "MachinistClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1Nkd1R14ZNVHsyfHCiyw_nd2stA-5PDseNM58dC5gVK0/edit"
        }
      ]
    },
    {
      "Name": "Sharpshooter",
      "Group": "Gunners",
      "Role": "DamageDealer",
      "Type": "SharpshooterClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1K3l9Uvgcb6QpJ-A5qccGEhhMRfps8FmU2Ean-lbC5sc/edit"
        }
      ]
    },
    {
      "Name": "Deathblade",
      "Group": "Assassins",
      "Role": "DamageDealer",
      "Type": "DeathbladeClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1ZLOhLB9bb9AN_Q7_eKukUnqI5E5w5Fb1oqryIA1ml8A/edit"
        }
      ]
    },
    {
      "Name": "Reaper",
      "Group": "Assassins",
      "Role": "DamageDealer",
      "Type": "ReaperClass",
      "ImageUrl": "https://maxmaninsto00.blob.core.windows.net/loa-img/reaper.jpg",
      "IconUrl": "https://maxmaninsto00.blob.core.windows.net/loa-img/reaper.svg",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1EsAOOw-QXbq5NiPxeAISsII3zE6ZSgyq1WIVgZ8-q7U/edit"
        }
      ]
    },
    {
      "Name": "Shadowhunter",
      "Group": "Assassins",
      "Role": "DamageDealer",
      "Type": "ShadowhunterClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1WMZP4Gj-zAsPGUfJWR382uBNN7m4JHULMpN9tn6bCtA/edit"
        }
      ]
    },
    {
      "Name": "Souleater",
      "Group": "Assassins",
      "Role": "DamageDealer",
      "Type": "SouleaterClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1Da0MFsuencYbmcFMo6cUPBEGubavgsebeYtR7iCtaoQ/edit"
        }
      ]
    },
    {
      "Name": "Aeromancer",
      "Group": "Specialists",
      "Role": "DamageDealer",
      "Type": "AeromancerClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1AiPHCB1oa56fM-l0B8ao-11-JYAdiA3qFtS339Dg3dQ/edit"
        }
      ]
    },
    {
      "Name": "Artist",
      "Group": "Specialists",
      "Role": "Support",
      "Type": "ArtistClass",
      "ImageUrl": "",
      "IconUrl": "",
      "Links": [
        {
          "Site": "Maxroll",
          "Url": ""
        },
        {
          "Site": "Nexus",
          "Url": "https://docs.google.com/document/d/1OlCBWkiQRt0odr6BoOotxTpzhDcoEAicv8vJdzJIViI/edit"
        }
      ]
    }
  ]`)) as ClassModel[];
};

const getBosses = () => {
  return firstLetterToLowerCase(JSON.parse(`[
    {
      "Name": "Valtan",
      "Type": "ValtanBoss",
      "ImageUrl": "",
      "Order": 0,
      "Gates": {
        "Solo": [
          {
            "Number": 1,
            "Gold": 240,
            "iLvlMin": 1415
          },
          {
            "Number": 2,
            "Gold": 360,
            "iLvlMin": 1415
          }
        ],
        "Normal": [
          {
            "Number": 1,
            "Gold": 300,
            "iLvlMin": 1415
          },
          {
            "Number": 2,
            "Gold": 450,
            "iLvlMin": 1415
          }
        ],
        "Hard": [
          {
            "Number": 1,
            "Gold": 400,
            "iLvlMin": 1445
          },
          {
            "Number": 2,
            "Gold": 700,
            "iLvlMin": 1445
          }
        ]
      }
    },
    {
      "Name": "Vykas",
      "Type": "VykasBoss",
      "ImageUrl": "",
      "Order": 1,
      "Gates": {
        "Solo": [
          {
            "Number": 1,
            "Gold": 280,
            "iLvlMin": 1430
          },
          {
            "Number": 2,
            "Gold": 520,
            "iLvlMin": 1430
          }
        ],
        "Normal": [
          {
            "Number": 1,
            "Gold": 350,
            "iLvlMin": 1430
          },
          {
            "Number": 2,
            "Gold": 650,
            "iLvlMin": 1430
          }
        ],
        "Hard": [
          {
            "Number": 1,
            "Gold": 500,
            "iLvlMin": 1460
          },
          {
            "Number": 2,
            "Gold": 1000,
            "iLvlMin": 1460
          }
        ]
      }
    },
    {
      "Name": "Kakul",
      "Type": "KakulBoss",
      "ImageUrl": "",
      "Order": 2,
      "Gates": {
        "Solo": [
          {
            "Number": 1,
            "Gold": 320,
            "iLvlMin": 1475
          },
          {
            "Number": 2,
            "Gold": 480,
            "iLvlMin": 1475
          },
          {
            "Number": 3,
            "Gold": 800,
            "iLvlMin": 1475
          }
        ],
        "Normal": [
          {
            "Number": 1,
            "Gold": 400,
            "iLvlMin": 1475
          },
          {
            "Number": 2,
            "Gold": 600,
            "iLvlMin": 1475
          },
          {
            "Number": 3,
            "Gold": 1000,
            "iLvlMin": 1475
          }
        ]
      }
    },
    {
      "Name": "Brelshaza",
      "Type": "BrelshazaBoss",
      "ImageUrl": "",
      "Order": 3,
      "Gates": {
        "Solo": [
          {
            "Number": 1,
            "Gold": 800,
            "iLvlMin": 1490
          },
          {
            "Number": 2,
            "Gold": 800,
            "iLvlMin": 1490
          },
          {
            "Number": 3,
            "Gold": 800,
            "iLvlMin": 1500
          },
          {
            "Number": 4,
            "Gold": 1280,
            "iLvlMin": 1520
          }
        ],
        "Normal": [
          {
            "Number": 1,
            "Gold": 1000,
            "iLvlMin": 1490
          },
          {
            "Number": 2,
            "Gold": 1000,
            "iLvlMin": 1490
          },
          {
            "Number": 3,
            "Gold": 1000,
            "iLvlMin": 1500
          },
          {
            "Number": 4,
            "Gold": 1600,
            "iLvlMin": 1520
          }
        ],
        "Hard": [
          {
            "Number": 1,
            "Gold": 1200,
            "iLvlMin": 1540
          },
          {
            "Number": 2,
            "Gold": 1200,
            "iLvlMin": 1540
          },
          {
            "Number": 3,
            "Gold": 1200,
            "iLvlMin": 1550
          },
          {
            "Number": 4,
            "Gold": 2000,
            "iLvlMin": 1560
          }
        ]
      }
    },
    {
      "Name": "Kayangel",
      "Type": "Boss",
      "ImageUrl": "",
      "Order": 4,
      "Gates": {
        "Solo": [
          {
            "Number": 1,
            "Gold": 640,
            "iLvlMin": 1540
          },
          {
            "Number": 2,
            "Gold": 960,
            "iLvlMin": 1540
          },
          {
            "Number": 3,
            "Gold": 1280,
            "iLvlMin": 1540
          }
        ],
        "Normal": [
          {
            "Number": 1,
            "Gold": 800,
            "iLvlMin": 1540
          },
          {
            "Number": 2,
            "Gold": 1200,
            "iLvlMin": 1540
          },
          {
            "Number": 3,
            "Gold": 1600,
            "iLvlMin": 1540
          }
        ],
        "Hard": [
          {
            "Number": 1,
            "Gold": 1000,
            "iLvlMin": 1580
          },
          {
            "Number": 2,
            "Gold": 1600,
            "iLvlMin": 1580
          },
          {
            "Number": 3,
            "Gold": 2200,
            "iLvlMin": 1580
          }
        ]
      }
    },
    {
      "Name": "Akkan",
      "Type": "AkkanBoss",
      "ImageUrl": "",
      "Order": 5,
      "Gates": {
        "Solo": [
          {
            "Number": 1,
            "Gold": 1400,
            "iLvlMin": 1580
          },
          {
            "Number": 2,
            "Gold": 1800,
            "iLvlMin": 1580
          },
          {
            "Number": 3,
            "Gold": 3600,
            "iLvlMin": 1580
          }
        ],
        "Normal": [
          {
            "Number": 1,
            "Gold": 1750,
            "iLvlMin": 1580
          },
          {
            "Number": 2,
            "Gold": 2250,
            "iLvlMin": 1580
          },
          {
            "Number": 3,
            "Gold": 4500,
            "iLvlMin": 1580
          }
        ],
        "Hard": [
          {
            "Number": 1,
            "Gold": 2250,
            "iLvlMin": 1600
          },
          {
            "Number": 2,
            "Gold": 2750,
            "iLvlMin": 1600
          },
          {
            "Number": 3,
            "Gold": 6000,
            "iLvlMin": 1600
          }
        ]
      }
    },
    {
      "Name": "Ivory Tower",
      "Type": "IvoryTowerBoss",
      "ImageUrl": "",
      "Order": 6,
      "Gates": {
        "Solo": [
          {
            "Number": 1,
            "Gold": 1600,
            "iLvlMin": 1600
          },
          {
            "Number": 2,
            "Gold": 2400,
            "iLvlMin": 1600
          },
          {
            "Number": 3,
            "Gold": 3200,
            "iLvlMin": 1600
          }
        ],
        "Normal": [
          {
            "Number": 1,
            "Gold": 2000,
            "iLvlMin": 1600
          },
          {
            "Number": 2,
            "Gold": 3000,
            "iLvlMin": 1600
          },
          {
            "Number": 3,
            "Gold": 4000,
            "iLvlMin": 1600
          }
        ],
        "Hard": [
          {
            "Number": 1,
            "Gold": 3500,
            "iLvlMin": 1620
          },
          {
            "Number": 2,
            "Gold": 4500,
            "iLvlMin": 1620
          },
          {
            "Number": 3,
            "Gold": 6500,
            "iLvlMin": 1620
          }
        ]
      }
    },
    {
      "Name": "Thaemine",
      "Type": "ThaemineBoss",
      "ImageUrl": "",
      "Order": 7,
      "Gates": {
        "Normal": [
          {
            "Number": 1,
            "Gold": 3500,
            "iLvlMin": 1610
          },
          {
            "Number": 2,
            "Gold": 4000,
            "iLvlMin": 1610
          },
          {
            "Number": 3,
            "Gold": 5500,
            "iLvlMin": 1610
          }
        ],
        "Hard": [
          {
            "Number": 1,
            "Gold": 5000,
            "iLvlMin": 1630
          },
          {
            "Number": 2,
            "Gold": 6000,
            "iLvlMin": 1630
          },
          {
            "Number": 3,
            "Gold": 9000,
            "iLvlMin": 1630
          },
          {
            "Number": 4,
            "Gold": 21000,
            "iLvlMin": 1630
          }
        ]
      }
    }
  ]`)) as BossModel[];
};

function firstLetterToLowerCase(item) {
  if (Array.isArray(item)) {
    return item.map(firstLetterToLowerCase);
  }
  else if (item !== null && typeof item === 'object') {
    return Object.keys(item)
      .reduce((acc, key) => {
        const newKey = key.charAt(0)
          .toLowerCase() + key.slice(1); // Convert first letter to lowercase
        acc[newKey] = firstLetterToLowerCase(item[key]);
        return acc;
      }, {});
  }
  return item;
}


export const configSerivce = {
  getClasses,
  getBosses
};