const sizeConfig = {
  navbar: {
    height: '3.5rem'
  },
  sidebar: {
    collapsed: {
      width: '4.125rem'
    },
    width: '13.75rem'
  },
  cards: {
    character: {
      aspectRatio: '2/1',
      minHeight: 135,
      minWidth: 270
    }
  },
  tables: {
    tracker: {
      cells: {
        pseudo: {
          width: "2rem"
        }
      }
    }
  },
  dialogs: {
    width: "600px",
    guild: {
      width: "min(calc(100% - 64px), 900px)",
      height: "350px",
      panel: {
        width: "300px",
      }
    }
  }
};

export default sizeConfig;
