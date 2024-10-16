type BossesModel = {
  name: string;
  type: string;
  imageUrl: string;
  gates: {
    [key: string]: {
      number: number;
      gold: number;
      iLvlMin: number;
    }[];
  }
}

export default BossesModel;