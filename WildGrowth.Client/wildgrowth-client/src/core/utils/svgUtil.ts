import parse from 'html-react-parser';

export const getSvgFromUrl = async (url: string) =>
  fetch(url)
    .then(response => response.text())
    .then(text => parse(text));
