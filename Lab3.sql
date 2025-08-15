create database Lab3;
use Lab3;
create table articulos(
id int not null identity,
nombre varchar(50) not null,
precio decimal(6,2),
stock float,
constraint pk_articulos primary key(id)
);
select*from articulos;

create table loginapp(
username varchar(100),
passsword varchar(100)
);
insert into loginapp values('Pablo', '12345');
select *from loginapp;