type BossModel = {
  name: string;
  type: string;
  imageUrl: string;
  order: number;
  gates: {
    [key: string]: {
      number: number;
      gold: number;
      iLvlMin: number;
    }[];
  }
}

export default BossModel;