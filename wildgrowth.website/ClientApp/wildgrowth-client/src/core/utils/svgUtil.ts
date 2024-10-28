import parse from 'html-react-parser';

const getSvgFromUrl = async (url: string) =>
  fetch(url)
    .then(response => response.text())
    .then(text => parse(text));

export const svgUtil = {
  getSvgFromUrl
};