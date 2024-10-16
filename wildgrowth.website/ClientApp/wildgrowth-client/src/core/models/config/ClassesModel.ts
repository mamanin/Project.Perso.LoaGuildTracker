type ClassesModel = {
  name: string;
  group: string;
  role: string;
  type: string;
  imageUrl: string;
  iconUrl: string;
  links: {
    site: string;
    url: string;
  }[];
}

export default ClassesModel;