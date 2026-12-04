"""Functions which helps the locomotive engineer to keep track of the train."""


# TODO: define the 'get_list_of_wagons' function
def get_list_of_wagons(*wagons):
    """Return a list of wagons.

    :param: arbitrary number of wagons.
    :return: list - list of wagons.
    """
    return list(wagons)


# TODO: define the 'fixListOfWagons()' function
def fix_list_of_wagons(each_wagons_id, missing_wagons):
    """Fix the list of wagons.

    :parm each_wagons_id: list - the list of wagons.
    :parm missing_wagons: list - the list of missing wagons.
    :return: list - list of wagons.
    """
    a, b, *middle, c = each_wagons_id
    each_wagons_id.remove(a)
    each_wagons_id.append(a)
    each_wagons_id.remove(b)
    each_wagons_id.append(b)
    missing_wagons.reverse()
    for id in missing_wagons:
        each_wagons_id.insert(1, id)
    return each_wagons_id


# TODO: define the 'add_missing_stops()' function
def add_missing_stops(route, **locations):
    """Add missing stops to route dict.

    :param route: dict - the dict of routing information.
    :param: arbitrary number of stops.
    :return: dict - updated route dictionary.
    """
    route.update({'stops': list(locations.values())})
    return route

# TODO: define the 'extend_route_information()' function
def extend_route_information(route, more_route_information):
    """Extend route information with more_route_information.

    :param route: dict - the route information.
    :param more_route_information: dict -  extra route information.
    :return: dict - extended route information.
    """
    combined = {**route, **more_route_information}
    return combined


# TODO: define the 'fix_wagon_depot()' function
def fix_wagon_depot(wagons_rows):
    """Fix the list of rows of wagons.

    :param wagons_rows: list[list[tuple]] - the list of rows of wagons.
    :return: list[list[tuple]] - list of rows of wagons.
    """
    row1, row2, row3 = zip(*wagons_rows)
    row1 = [wagon for wagon in row1]
    row2 = [wagon for wagon in row2]
    row3 = [wagon for wagon in row3]
    combined = []
    combined.append(row1)
    combined.append(row2)
    combined.append(row3)
    return combined
   
    
