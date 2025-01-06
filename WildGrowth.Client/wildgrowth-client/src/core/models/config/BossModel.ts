type BossModel = {
  id: string;
  label: string;
  type: string;
  imageUrl: string;
  order: number;
  gates: {
    [key: string]: {
      number: number;
      gold: number;
      iLvlMin: string;
    }[];
  }
}

export default BossModel;
